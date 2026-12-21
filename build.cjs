'use strict'
// Journey Plus 0.2.0 | LicenseRef-MITNC-1.0
// This build operates on a private working copy. It never installs into a game directory.
const fs = require('node:fs')
const path = require('node:path')
const crypto = require('node:crypto')
const assert = require('node:assert/strict')
const {execFileSync} = require('node:child_process')

const events = ['time_Create_0', 'time_Step_1', 'time_Draw_64',
  'mainchara_Step_0', 'base_writer_Step_0', 'base_writer_Alarm_0']
  .map(s => 'gml_Object_obj_' + s)
const tools = name => path.join(__dirname, 'tools', name)
const hash = file => crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex')

function inspect(file) {
  const bytes = fs.readFileSync(file)
  const u = i => bytes.readUInt32LE(i)
  assert.equal(bytes.toString('ascii', 0, 4), 'FORM', 'Expected a GameMaker data file')
  assert.equal(u(4), bytes.length - 8, 'Incomplete data file')
  const chunks = Object.create(null)
  for (let p = 8; p < bytes.length; p += 8 + u(p + 4)) {
    assert(p + 8 + u(p + 4) <= bytes.length, 'Invalid chunk size')
    chunks[bytes.toString('ascii', p, p + 4)] = p + 8
  }
  for (const id of ['GEN8','ROOM','OBJT','FONT','CODE','STRG','TXTR','AUDO']) {
    assert(chunks[id], 'Missing chunk ' + id)
  }
  assert(bytes[chunks.GEN8 + 1] === 16 && u(chunks.ROOM) === 336 &&
    u(chunks.OBJT) === 1709 && u(chunks.CODE) === 6272, 'Unsupported game layout')
  const s = chunks.STRG
  let pos = s + 4 + 4 * u(s), external = 0
  for (let i = 0; i < u(s); i++) {
    if (pos !== u(s + 4 + 4 * i)) external++
    pos += 5 + u(pos)
    assert(pos <= chunks.TXTR - 8, 'Invalid string pool')
  }
  assert(external === 0 || external === 14002, 'Unrecognized localization layout')
  const code = []
  for (let i = 0; i < u(chunks.CODE); i++) {
    const p = u(chunks.CODE + 4 + i * 4), n = u(p)
    code.push([bytes.toString('utf8', n, bytes.indexOf(0, n)), u(p + 4)])
  }
  return {external, code, patched: bytes.includes(Buffer.from('jp_has_zh')) ||
    bytes.includes(Buffer.from('jp_seen'))}
}

function main() {
  if (process.argv.length !== 5) {
    console.log('Usage: node build.cjs <data.win> <UndertaleModCli.exe> <new-output-directory>')
    process.exitCode = 2
    return
  }
  const [input, cli, output] = process.argv.slice(2).map(f => path.resolve(f))
  assert(fs.statSync(input).isFile() && fs.statSync(cli).isFile(), 'Input and CLI must be files')
  assert(!fs.existsSync(output), 'Choose a new output directory. Existing files will not be replaced.')
  const original = inspect(input)
  assert(!original.patched, 'Journey Plus already detected. Use a clean backup.')
  const before = hash(input)
  fs.mkdirSync(output)
  const work = fs.mkdtempSync(path.join(output, '.local-'))
  const at = name => path.join(work, name)
  const run = (exe, args) => execFileSync(exe, args, {
    cwd: work, stdio: 'inherit', windowsHide: true,
    env: {...process.env, TEMP: work, TMP: work, DOTNET_CLI_TELEMETRY_OPTOUT: '1'}
  })
  const node = (name, ...args) => run(process.execPath, [tools(name), ...args])
  fs.copyFileSync(input, at('base.win'), fs.constants.COPYFILE_EXCL)
  assert.equal(hash(at('base.win')), before)
  // Only the supported external-font layout needs normalization.
  if (original.external) node('normalize.cjs')
  else fs.copyFileSync(at('base.win'), at('mirror.win'))
  run(cli, ['dump', at('mirror.win'), '-o', at('orig'), ...events.flatMap(n => ['-c', n])])
  node('inject.cjs', original.external ? 'zh' : 'en')
  run(cli, ['load', at('mirror.win'), '-s', tools('mod.csx'), '-o', at('compiled.win'), '-f'])
  let result = at('compiled.win')
  if (original.external) {
    node('merge.cjs')
    node('normalize.cjs', 'final.win', 'check.win')
    assert.equal(hash(at('check.win')), hash(result), 'Localization round trip failed')
    result = at('final.win')
  }
  const after = inspect(result)
  assert(after.patched && after.external === original.external, 'Output verification failed')
  const changed = []
  after.code.forEach(([name, len], i) => {
    assert.equal(name, original.code[i][0])
    if (len !== original.code[i][1]) changed.push(name)
  })
  assert.deepEqual(changed.sort(), events.slice().sort(), 'Unexpected event changes')
  assert.equal(hash(input), before, 'Source changed during build')
  const target = path.join(output, 'data.win')
  fs.copyFileSync(result, target, fs.constants.COPYFILE_EXCL)
  assert.equal(hash(target), hash(result))
  // Only remove explicitly named intermediates created inside this fresh working directory.
  for (const name of events) {
    for (const sub of ['orig/CodeEntries', 'patched']) fs.unlinkSync(at(sub + '/' + name + '.gml'))
  }
  for (const name of ['base.win','mirror.win','compiled.win','final.win','check.win']) {
    if (fs.existsSync(at(name))) fs.unlinkSync(at(name))
  }
  for (const sub of ['orig/CodeEntries','orig','patched','']) {
    if (fs.readdirSync(at(sub)).length === 0) fs.rmdirSync(at(sub))
  }
  console.log('Journey Plus 0.2.0 built. Your input is unchanged. Keep the entire output folder private.')
}
try { main() } catch (err) {
  console.error('Build stopped. Do not install an incomplete output. Keep build logs private.')
  console.error(err.message)
  process.exitCode = 1
}
