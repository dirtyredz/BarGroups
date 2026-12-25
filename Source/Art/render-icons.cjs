// Node 22 and locally installed Chrome. Rasterize the SVGs together in one offline page.
const fs = require('node:fs')
const path = require('node:path')
const {pathToFileURL} = require('node:url')
const {execFileSync} = require('node:child_process')

process.chdir(__dirname)
const sources = ['Icons', 'UI', 'Preview'].flatMap(dir =>
  fs.readdirSync(dir).filter(name => name.endsWith('.svg')).map(name => path.join(dir, name)))
const images = sources.map(file => 'data:image/svg+xml;base64,' + fs.readFileSync(file, 'base64'))
const temp = path.resolve('../../.tmp')
fs.mkdirSync(temp, {recursive:true})
const profile = fs.mkdtempSync(path.join(temp, 'art-'))
const page = path.join(profile, 'render.html')
fs.writeFileSync(page, `<!doctype html><body><canvas width="128" height="128"></canvas>
${images.map(src => '<img src="' + src + '">').join('')}
<script>
onload = () => {
  const canvas = document.querySelector('canvas')
  const ctx = canvas.getContext('2d')
  document.body.textContent = Array.from(document.images, img => {
    ctx.clearRect(0,0,128,128)
    ctx.drawImage(img,0,0,128,128)
    return canvas.toDataURL()
  }).join(' ')
}
</script>`)
const html = execFileSync(process.env.CHROME || 'C:/Program Files/Google/Chrome/Application/chrome.exe', [
  '--headless','--disable-gpu','--disable-background-networking','--disable-component-update',
  '--disable-sync','--no-first-run','--no-default-browser-check','--user-data-dir=' + profile,
  '--dump-dom',pathToFileURL(page).href
], {windowsHide:true, encoding:'utf8', timeout:30000})
const pngs = [...html.matchAll(/data:image\/png;base64,([A-Za-z0-9+/=]+)/g)]
if (pngs.length !== sources.length) throw Error('Incomplete SVG render')
sources.forEach((file,i) => {
  const output = path.join('../../Textures/BarGroups', file.replace('.svg','.png'))
  fs.mkdirSync(path.dirname(output), {recursive:true})
  fs.writeFileSync(output, Buffer.from(pngs[i][1], 'base64'))
})
console.log('Rendered', sources.length, 'textures')
