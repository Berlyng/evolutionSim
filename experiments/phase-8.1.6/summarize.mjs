import {readFileSync, writeFileSync, mkdirSync, existsSync} from 'node:fs'
import {fileURLToPath} from 'node:url'
process.chdir(fileURLToPath(new URL('.', import.meta.url)))
mkdirSync('summaries',{recursive:true})
const read = p => existsSync(p) ? readFileSync(p,'utf8').trim().split(/\r?\n/).filter(Boolean).map(s=>JSON.parse(s)) : []
const avg = a => a.reduce((s,n)=>s+n,0)/a.length
const round = n => +n.toFixed(5)
const runs=['paired','extended','scale','long','deep','extra'].flatMap(series=>read(series+'/runs.jsonl').map(r=>({...r,series})))
const keys=['series','revision','mode','seed','initial','limit']
const grouped=Object.groupBy(runs,r=>keys.map(k=>r[k]).join(','))
const rows=[]
for(const [key,a] of Object.entries(grouped)){
  const times=a.map(r=>r.total).sort((x,y)=>x-y)
  const n=a.length, mid=Math.floor(n/2), mean=avg(times)
  const sd=n>1?Math.sqrt(times.reduce((s,t)=>s+(t-mean)**2,0)/(n-1)):null
  const by=f=>avg(a.map(f)), cycles=by(r=>r.cycles), processed=by(r=>r.processed)
  const v={...Object.fromEntries(keys.map(k=>[k,a[0][k]])),n,mean,
    median:(times[mid]+times[n-1-mid])/2,minS:times[0],maxS:times.at(-1),sd,cv:sd===null?null:100*sd/mean,
    init:by(r=>r.init),cycleMs:cycles?1000*by(r=>r.stepTime)/cycles:null,cps:cycles/mean,
    worstMs:1000*Math.max(...a.map(r=>r.worst)),peakMB:Math.max(...a.map(r=>r.peak))/1e6,
    allocatedMB:by(r=>r.allocated)/1e6,bytesCycle:cycles?by(r=>r.allocated)/cycles:null,
    bytesOrganism:processed?by(r=>r.allocated)/processed:null,organismsSec:processed/mean,
    effective:cycles?processed/cycles:null,pausePct:100*by(r=>r.pauses)/mean,
    gc0:by(r=>r.gc[0]),gc1:by(r=>r.gc[1]),gc2:by(r=>r.gc[2]),
    ...Object.fromEntries(['cycles','min','max','final','processed','births','deaths','species','stop'].map(k=>[k,a[0][k]]))}
  rows.push(Object.fromEntries(Object.entries(v).map(([k,x])=>[k,typeof x==='number'?round(x):x])))
}
writeFileSync('summaries/series.csv',[Object.keys(rows[0]),...rows.map(r=>Object.values(r))].map(a=>a.join(',')).join('\n')+'\n')
const colors=['#006e72','#b8461b','#4d53ac','#905000','#864576','#22662e']
const esc=x=>String(x).replaceAll('&','&amp;').replaceAll('<','&lt;')
function chart(id,title,xlabel,ylabel,series,source){
  if(!series.length || series.some(s=>s.points.length<2))return
  const pts=series.flatMap(s=>s.points)
  const mx=Math.max(...pts.map(p=>p[0])), my=Math.max(...pts.map(p=>p[1]))||1
  const x=v=>100+760*v/mx,y=v=>375-270*v/my
  let svg='<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 920 465" font-family="Segoe UI, sans-serif" fill="#142f42"><rect width="920" height="465" fill="white"/>'
  function label(a,b,t,size=13,anchor='start',color='#142f42'){
    svg+='<text x="'+a+'" y="'+b+'" text-anchor="'+anchor+'" fill="'+color+'" font-size="'+size+'">'+esc(t)+'</text>'
  }
  label(22,29,title,21)
  label(22,88,ylabel,14)
  for(let i=0;i<=5;i++){
    const yy=y(my*i/5)
    svg+='<path d="M100 '+yy+'H860" stroke="#d5e3e8"/>'
    label(90,yy+4,+(my*i/5).toPrecision(4),12,'end')
    label(x(mx*i/5),395,+(mx*i/5).toPrecision(5),12,'middle')
  }
  series.forEach(({name,points},i)=>{
    const c=colors[i%colors.length]
    label(25+i*145,57,name,14,'start',c)
    const xy=points.map(([a,b])=>[round(x(a)),round(y(b))])
    svg+='<polyline fill="none" stroke="'+c+'" stroke-width="2" points="'+xy.join(' ')+'"/>'
    xy.forEach(([a,b],j)=>svg+='<circle cx="'+a+'" cy="'+b+'" r="3" fill="'+c+'"><title>'+points[j].join(' / ')+'</title></circle>')
  })
  label(480,418,xlabel,14,'middle')
  label(20,450,'Fuente · experiments/phase-8.1.6/'+source,12)
  writeFileSync('summaries/'+id+'.svg',svg+'</svg>\n')
}
const scale=rows.filter(r=>r.series==='scale'&&r.limit===100)
for(const [id,key,y] of [['cost','cycleMs','ms por ciclo'],['ram','peakMB','Pico residente (MB)']]){
  chart(id,'Rápido · hasta C100, semilla 42 (50 000 termina en C83)','Población inicial (organismos)',y,
    [{name:'Sin calentamiento',points:scale.map(r=>[r.initial,r[key]])}],'scale/runs.jsonl')
}
const paired=rows.filter(r=>r.series==='paired'&&r.revision==='4d024b4')
for(const [id,key,y] of [['speed','cps','Ciclos/s'],['bytes','allocatedMB','Asignación acumulada (MB)']]){
  chart(id,'Coste por modo · 1000 fundadores, semilla 42','Límite de ciclos',y,
    ['normal','fast'].map(m=>({name:m==='fast'?'Rápido':'Normal',points:paired.filter(r=>r.mode===m).map(r=>[r.limit,r[key]])})),'paired/runs.jsonl')
}
const long=runs.filter(r=>r.series==='long')
const seeds=long.filter(r=>r.limit===5000)
for(const [key,title,y] of [['n','Población','Individuos'],['species','Grupos detectados','Grupos'],['lineages','Linajes históricos','Registros']]){
  chart(key,title+' · rápido C5000, 1000 fundadores','Ciclo',y,seeds.map(r=>({name:'s = '+r.seed,points:r.samples.map(t=>[t.c,t[key]])})),'long/runs.jsonl')
}
const last=long.find(r=>r.limit===10000)
if(last)chart('memory','Memoria · rápido C10000, semilla 42','Ciclo','MB',
  ['rss','heap','loh'].map(key=>({name:key.toUpperCase(),points:last.samples.map(t=>[t.c,t[key]/1e6])})),'long/runs.jsonl')
const worlds=read('isolation/runs.jsonl')
if(worlds.length)chart('worlds','Mundos independientes · 200 fundadores por mundo, C30','Mundos','Segundos totales',
  [true,false].map(a=>({name:a?'Intercalado':'Secuencial',points:worlds.filter(r=>r.alternate===a).map(r=>[r.count,r.total])})),'isolation/runs.jsonl')
if(seeds.length){
  const gaps=seeds.map(r=>[r.seed,...[0,1,2].map(i=>r.samples.filter((t,j)=>t.regions[i]===0&&(j===0||r.samples[j-1].regions[i]>0)).length)])
  writeFileSync('summaries/gaps.csv','seed,region0,region1,region2\n'+gaps.join('\n')+'\n')
}

// Comparaciones categóricas sin interpolar entre componentes.
function bars(id,title,unit,labels,series,source){
  const h=128+labels.length*34
  const max=Math.max(...series.flatMap(s=>s.values),1)
  let body='<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 950 '+h+'" font-family="Segoe UI, sans-serif" fill="#142f42"><rect width="950" height="'+h+'" fill="white"/>'
  const text=(x,y,s,color='#142f42',size=13)=>{body+='<text x="'+x+'" y="'+y+'" fill="'+color+'" font-size="'+size+'">'+esc(s)+'</text>'}
  text(18,28,title,'#142f42',19)
  text(18,52,unit)
  series.forEach((s,j)=>text(410+j*145,52,s.name,colors[j]))
  labels.forEach((label,i)=>{
    const y=73+i*34
    text(18,y+13,label)
    series.forEach(({values},j)=>{
      const length=values[i]*590/max
      body+='<rect x="251" y="'+(y+j*13)+'" width="'+length+'" height="11" fill="'+colors[j]+'"/>'
      text(257+length,y+10+j*13,values[i].toFixed(2),colors[j],11)
    })
  })
  text(18,h-10,'Fuente · experiments/phase-8.1.6/'+source,'#142f42',12)
  writeFileSync('summaries/'+id+'.svg',body+'</svg>\n')
}
const modes=['normal','fast'],titles=['Normal','Rápido']
if(seeds.length)bars('gaps','Inicio de intervalos vacíos · rápido C5000','Episodios observados cada 250 ciclos',['Valle','Bosque','Llanura'],
  [{name:'6 semillas',values:[0,1,2].map(i=>seeds.reduce((n,r)=>n+r.samples.filter((t,j)=>!t.regions[i]&&(!j||r.samples[j-1].regions[i])).length,0))}],'long/runs.jsonl')
for(const kind of ['cpu','stages']){
  if(!existsSync(kind+'/normal.json'))continue
  const data=modes.map(m=>JSON.parse(readFileSync(kind+'/'+m+'.json','utf8')))
  const groups=data.map(d=>kind==='cpu'?Object.fromEntries(d.groups.map(v=>[v.name,v.pct])):Object.fromEntries(Object.entries(d.Totals).map(([k,v])=>[k,1000*v[0]/d.Frequency])))
  const labels=[...new Set(groups.flatMap(Object.keys))]
  bars(kind,kind==='cpu'?'Tiempo muestreado dentro de Step · 30 + 150 ciclos, semilla 42':'Tiempo por bloque · C150, semilla 42, instrumentado',
    kind==='cpu'?'% por primera categoría reconocida':'ms acumulados',labels,titles.map((name,j)=>({name,values:labels.map(k=>groups[j][k]??0)})),kind+'/{normal,fast}.json')
  if(kind==='stages'){
    const rows=['mode,block,calls,ms,pct,allocated']
    data.forEach((d,j)=>{
      const sum=Object.values(d.Totals).reduce((s,v)=>s+v[0],0)
      for(const [key,[ticks,bytes,calls]] of Object.entries(d.Totals))
        rows.push([modes[j],key,calls,round(ticks*1000/d.Frequency),round(ticks*100/sum),bytes])
    })
    writeFileSync('summaries/stages.csv',rows.join('\n')+'\n')
  }
}
