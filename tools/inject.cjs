const fs = require('fs'), assert = require('assert/strict'), path=require('path')
const get = f => fs.readFileSync(f,'utf8').replace(/\r/g,'')
const src = f => get(path.join(__dirname,'..','src',f+'.gml'))
const points = JSON.parse(get(path.join(__dirname,'..','src','points.json')))
const out='patched'
fs.mkdirSync(out,{recursive:true})
const init=src('start').replace('global.jp_has_zh = 1;', process.argv[2] === 'en' ? '' : 'global.jp_has_zh = 1;').replace('global.jp_en = 0;', process.argv[2] === 'en' ? 'global.jp_en = 1; global.jp_has_zh = 0;' : 'global.jp_en = 0;').replace('// @POINTS',points.map(([room,zh,en],n)=>'global.jp_id['+n+'] = '+room+'; global.jp_zh['+n+'] = "'+zh+'"; global.jp_eng['+n+'] = "'+en+'";').join('\n'))
const render=src('draw').replace(/\/\/ @([A-Z]+)\((.+)\)/g,(m,kind,raw)=>{
 const [x,y,a,b,c,d]=raw.split(',')
 const pos=(i,j)=>'jpL + ('+i+') * jpS, jpT + ('+j+') * jpS'
 if(kind==='RECT')return 'draw_set_color('+c+'); draw_rectangle('+pos(x,y)+', '+pos(a,b)+', '+d+');'
 return 'draw_set_color('+b+'); draw_text_transformed('+pos(x,y)+', '+a+', jpS * '+c+', jpS * '+c+', 0);'
})
function once(g,term,sub){assert.equal(g.split(term).length,2,term);return g.replace(term,()=>sub)}
function edit(name,fn){
 const file='gml_Object_obj_'+name+'.gml'
 const original=get('orig/CodeEntries/'+file)
 assert(!original.includes('global.jp_'),'Already patched. Supply a clean input file.')
 const s=fn(original)
 fs.writeFileSync(out+'/'+file,s)
}
edit('time_Create_0',g=>g+'\n'+init)
edit('time_Step_1',g=>once(g,'if (control_check(2))',src('control')+'\nif (control_check(2) && !global.jp_fast && global.jp_mode == 0 && !instance_exists(obj_choicer))'))
edit('time_Draw_64',g=>g+'\n'+render)
edit('mainchara_Step_0',g=>'var jpX0 = x; var jpY0 = y;\n'+once(g,'if (control_check_pressed(0))',src('walk')+'\nif (control_check_pressed(0))'))
edit('base_writer_Step_0',g=>src('dialogue')+'\n'+g)
edit('base_writer_Alarm_0',g=>once(once(g,'var advance = 1;', 'var jpFactor = 1;\nif (global.jp_fast && (object_index == OBJ_WRITER || object_index == OBJ_NOMSCWRITER) && !instance_exists(obj_choicer)) jpFactor = global.jp_gain[global.jp_rate];\nvar advance = jpFactor;'),'alarm[0] = delay;', 'if (jpFactor > 1 && delay > 1) delay = ceil(delay / jpFactor);\nalarm[0] = delay;'))


