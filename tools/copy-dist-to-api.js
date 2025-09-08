const fs = require('fs')
const fsp = require('fs/promises')
const path = require('path')

const src = path.resolve(__dirname, '../OnlineDers-frontend/dist')
const dst = path.resolve(__dirname, '../OnlineDers.API/wwwroot')

;(async () => {
  try {
    if (!fs.existsSync(src)) {
      console.error('dist bulunamadı, önce npm run build çalıştırın.')
      process.exit(1)
    }
    await fsp.rm(dst, { recursive: true, force: true })
    await fsp.mkdir(dst, { recursive: true })
    await fsp.cp(src, dst, { recursive: true, force: true })
    console.log('FE build wwwroot içine kopyalandı:', dst)
  } catch (e) {
    console.error('Kopyalama hatası:', e)
    process.exit(1)
  }
})()


