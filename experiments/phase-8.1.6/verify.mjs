import {readFileSync} from 'node:fs'
import {fileURLToPath} from 'node:url'
import assert from 'node:assert/strict'
process.chdir(fileURLToPath(new URL('.',import.meta.url)))
const read=p=>readFileSync(p+'/runs.jsonl','utf8').trim().split(/\r?\n/).map(s=>JSON.parse(s))
const golden=new Map([[42,[7142,2]],[123,[9447,2]],[2026,[6965,2]],[9999,[9862,3]],[123456,[7337,2]],[98765,[3933,2]]])
for(const [series,n] of Object.entries({paired:28,extended:4,scale:32,deep:14,long:7,extra:1})){
  const rows=read(series)
  assert.equal(rows.length,n)
  for(const r of rows){
    assert.equal(r.initial+r.births-r.deaths,r.final)
    assert.ok(r.stop==='limit'&&r.cycles===r.limit||r.stop==='extinct'&&r.final===0)
    for(const t of r.samples){
      assert.equal(t.regions.reduce((a,b)=>a+b),t.n)
      assert.equal(r.initial+t.births-t.deaths,t.n)
      for(const v of Object.values(t))if(typeof v==='number')assert.ok(Number.isFinite(v))
    }
    if(series==='long'&&r.limit===5000){
      assert.deepEqual([r.final,r.species],golden.get(r.seed))
      golden.delete(r.seed)
    }
  }
}
assert.equal(golden.size,0)
const extra=read('extra')[0]
for(const r of read('long').filter(r=>r.seed===42)){
  for(const [i,t] of r.samples.entries()){
    for(const k of ['c','n','species','lineages','ended','observations','events','births','deaths','migrations','regions','plants','CarcassBiomass']){
      assert.deepEqual(t[k],extra.samples[i][k],k+' en C'+t.c)
    }
  }
}
for(const r of read('isolation'))assert.equal(r.checks,30*r.count+15)
console.log('Series, balances, extensiones, muestras comunes y aislamiento correctos')
