import cryptoJs from "crypto-js";

const KEY = "1q2w#E$R";
const IV = "12345678";

// DES加密
export const encryptDes = (message) => {
  var keyHex = cryptoJs.enc.Utf8.parse(KEY);
  var ivHex = cryptoJs.enc.Utf8.parse(IV);
  var option = { iv: ivHex, mode: cryptoJs.mode.CBC, padding: cryptoJs.pad.Pkcs7 };
  var encrypted = cryptoJs.DES.encrypt(message, keyHex, option);
  // let Base64 = require('js-base64').Base64;
  return cryptoJs.enc.Base64.stringify(encrypted.ciphertext);
  // return encrypted.ciphertext.toString()
};

// DES解密
export const decryptDes = (message) => {
  var keyHex = cryptoJs.enc.Utf8.parse(KEY);
  var ivHex = cryptoJs.enc.Utf8.parse(IV);

  const base64 = cryptoJs.enc.Base64.parse(message);
  const src = cryptoJs.enc.Base64.stringify(base64);
  var decrypted = cryptoJs.DES.decrypt(
    // {
    //   ciphertext: cryptoJs.enc.Hex.parse(message)
    // },
    src,
    keyHex,
    {
      iv: ivHex,
      mode: cryptoJs.mode.CBC,
      padding: cryptoJs.pad.Pkcs7
    }
  );
  return decrypted.toString(cryptoJs.enc.Utf8);
};
