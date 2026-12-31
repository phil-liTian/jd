/*!
 * statistics 1.0.1
 * http://jquery.com/
 *
 * @author: LiangYi
 * @author: Fanli
 * Date: 2018-03-13T14:12Z
 */
// document.write("<script type='module' src='main.js'></script>")
async function loadScript() {
  return new Promise((resolve, reject) => {
    var script = document.createElement('script')
    script.src = '/config.js'
    script.type = 'text/javascript'
    script.onload = () => resolve()
    document.head.appendChild(script)
  })
}

async function getValue(v) {
  await loadScript()
  return config_domain + v
}
