import CryptoJs from 'crypto-js/index'
const key = 'waq39miqxkgul87j'
const iv = 'qlgbihfeyn5y87au'

function encParse(key) {
  // key = CryptoJs.enc.Utf8.parse(key);
  return CryptoJs.enc.Latin1.parse(key)
}

export const enCrypto = function enCrypto(value) {
  const cryptoer = CryptoJs.AES.encrypt(value, encParse(key), {
    mode: CryptoJs.mode.CBC,
    padding: CryptoJs.pad.Pkcs7,
    iv: encParse(iv),
  })
  return cryptoer.ciphertext.toString(CryptoJs.enc.Base64)
}
