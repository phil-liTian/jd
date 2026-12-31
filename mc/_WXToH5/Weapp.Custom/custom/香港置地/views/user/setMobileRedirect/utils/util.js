import CryptoJs from 'crypto-js/index'
const key = '61968BA758B3D758'
const iv = '9697A9C24A397B3A'

function encParse (key) {
  // key = CryptoJs.enc.Utf8.parse(key);
  return CryptoJs.enc.Latin1.parse(key)
}

export const enCrypto = function enCrypto (value) {
  const cryptoer = CryptoJs.AES.encrypt(value, encParse(key), {
    mode: CryptoJs.mode.CBC,
    padding: CryptoJs.pad.Pkcs7,
    iv: encParse(iv),
  })
  return cryptoer.ciphertext.toString(CryptoJs.enc.Base64)
}
