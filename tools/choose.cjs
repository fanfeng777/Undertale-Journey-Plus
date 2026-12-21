'use strict'
// Optional Windows file chooser. No paths are interpolated into PowerShell.
const {execFileSync} = require('node:child_process')
const fs = require('node:fs')
const path = require('node:path')
const choose = [
  'Add-Type -AssemblyName System.Windows.Forms',
  '[Console]::OutputEncoding=[Text.UTF8Encoding]::new($false)',
  '$picker=New-Object System.Windows.Forms.OpenFileDialog',
  '$picker.Filter="UNDERTALE|data.win"',
  '$picker.Title="Select your original UNDERTALE data.win"',
  'if($picker.ShowDialog() -ne "OK"){exit 0}',
  '$game=$picker.FileName',
  '$picker.FileName=""',
  '$picker.Title="Select UndertaleModCli.exe 0.9.2.0"',
  '$picker.Filter="UndertaleModCli|UndertaleModCli.exe"',
  'if($picker.ShowDialog() -ne "OK"){exit 0}',
  'Write-Output $game',
  'Write-Output $picker.FileName'
].join('; ')
try {
  const ps = path.join(process.env.SystemRoot,'System32','WindowsPowerShell','v1.0','powershell.exe')
  const selection = execFileSync(ps, ['-NoProfile','-STA','-Command',choose], {encoding:'utf8'}).trim()
  if (!selection) { console.log('Cancelled.'); process.exit(0) }
  const [input,cli] = selection.split(/\r?\n/)
  if (!input || !cli || path.basename(cli).toLowerCase() !== 'undertalemodcli.exe') {
    throw new Error('Please select UndertaleModCli.exe.')
  }
  const root = path.resolve(__dirname,'..')
  let name = 'PRIVATE-BUILD', next = 2
  while (fs.existsSync(path.join(root,name))) name = 'PRIVATE-BUILD-' + next++
  execFileSync(process.execPath, [path.join(root,'build.cjs'), input, cli,
    path.join(root,name)], {stdio:'inherit'})
  console.log('Output: ' + name + '\\data.win')
  console.log('Read README.md before installation. Back up the original file first.')
} catch {
  console.error('No completed build. See README.md for manual instructions.')
  process.exitCode = 1
}
