package com.jd.mallcoo.custom.host.mp.web;

import org.junit.Test;

import java.nio.charset.StandardCharsets;
import java.security.*;
import java.security.spec.PKCS8EncodedKeySpec;
import java.security.spec.X509EncodedKeySpec;
import java.util.*;
import java.util.stream.Collectors;

import static org.junit.Assert.assertTrue;

/**
 * Unit test for simple App.
 */
public class AppTest 
{
    /**
     * Rigorous Test :-)
     */
    @Test
    public void shouldAnswerWithTrue()
    {
        assertTrue( true );
    }

    @Test
    public void  ListTest(){
        List<Long> list1 = Arrays.asList(1L, 2L, 3L, 4L, 5L);
        List<Long> list2 = Arrays.asList(3L, 4L, 5L, 6L, 7L);

        // 获取list1中不存在于list2的元素
        List<Long> uniqueInList1 = list1.stream()
                .filter(item -> !list2.contains(item))
                .collect(Collectors.toList());

        // 获取list2中不存在于list1的元素
        List<Long> uniqueInList2 = list2.stream()
                .filter(item -> !list1.contains(item))
                .collect(Collectors.toList());

        System.out.println("list1中不存在于list2的元素: " + uniqueInList1);
        System.out.println("list2中不存在于list1的元素: " + uniqueInList2);
    }

    /**
     * 获取公钥和私钥
     * @throws NoSuchAlgorithmException
     */
    @Test
    public  void getRsa() throws NoSuchAlgorithmException {

        KeyPairGenerator keyPair = KeyPairGenerator.getInstance("RSA");
        keyPair.initialize(1024);
        KeyPair kp = keyPair.generateKeyPair();

// 获取公钥
        byte[] pubKey = kp.getPublic().getEncoded();
// 获取私钥（pkcs8格式）
        byte[] priKey = kp.getPrivate().getEncoded();
        System.out.println("----- Public Key (hex) -----");
        System.out.println(bytesToHex(pubKey));

        System.out.println("\n----- Private Key (hex) -----");
        System.out.println(bytesToHex(priKey));
    }


    private static String bytesToHex(byte[] bytes) {
        StringBuilder sb = new StringBuilder(bytes.length * 2);
        for (byte b : bytes) {
            sb.append(String.format("%02X", b));
        }
        return sb.toString();
    }

//
//    Connected to the target VM, address: '127.0.0.1:53119', transport: 'socket'
//        ----- Public Key (hex) -----
//        30819F300D06092A864886F70D010101050003818D003081890281810094334560592094246811ADAD72855CE2B46A0003AB3545B381EFE2EB1BC122E683589B04DF30801373DFC348487F43F9A426788DEE98619BA484BB6DE109299E41FE0CCB902F3F381ECC35CCA2216337CB1AF741230BF0FD9905B848D707B05A2FCA86797862B8E7CC41718213BCA37A0F6488F762EC37F43E29DA241EA39CC50203010001
//
//----- Private Key (hex) -----
//        30820276020100300D06092A864886F70D0101010500048202603082025C0201000281810094334560592094246811ADAD72855CE2B46A0003AB3545B381EFE2EB1BC122E683589B04DF30801373DFC348487F43F9A426788DEE98619BA484BB6DE109299E41FE0CCB902F3F381ECC35CCA2216337CB1AF741230BF0FD9905B848D707B05A2FCA86797862B8E7CC41718213BCA37A0F6488F762EC37F43E29DA241EA39CC5020301000102818024E4BAA1A8AE7692B5A1A905E3DB956B0E94D0DA18F6131B03FEEF13AE7E1F2D1987A657C9242ECE28EB8C96E30D63A3B31CACA850BC78982195B57F3E2564C98FF63F402BBFC155AFC34BF6C53AD9E003CADA0A203CFC7CCDB0A2842F3A5E9508CB46716511545CF2855B661F78D68C3C3EC639D9DBA7E0BFFC7643818057A1024100FAC8E61E234EBF1D174895E4F25B757A77DC02A9BBC33C764DE73F8ABFC5DB5F34A5C56B4F501663639F5DA0B49B381A694F8D2D07A7CBB6CDE21065F2F1C18902410097483E695779B8F68FCEA1DD880C9D87626BD9AA76B8E6961A602ABEB8F5F3EEBC6FE922B12A767BD3D872D1CEDE0AA713EB5D08B2240E66A5400C6629C05E5D0241008D784B27F12EF8EC8637F226E6F8E4FAA326BF71D473BC65D8687D15DE3CD5158DF37DBC9D4F4671E6BEFDE82C39EB9A2A922FC7992BF4E5389B3038F2A5A25102401F1E6C402D0F4BDDE41D042CD6B4899EF4BEECAA64FB89EB2C87C5A32FD6E013A6CD7A6E79751BA443228E13DC72CE4C2A0BCB3A63B28907D24C4780A86BFABD02403CBD527CB41B5C569BCB0E2F1F540D90DA736E9F0586156E4404E556F05C6A51280695F1555DAB723A66177FDF125BE7105BAB2BF986B9B1D67A4223CDD66C76
//    Disconnected from the target VM, address: '127.0.0.1:53119', transport: 'socket'
    @Test
    public  void sign() {
        Map<String, String> params = new HashMap<>();
        params.put("amount", "100");
        params.put("currency", "CNY");
        params.put("orderId", "20250814123456");

        // PKCS#8 私钥，仅示例，需换成自己的
        String hexPriKey = "30820276020100300D06092A864886F70D0101010500048202603082025C0201000281810094334560592094246811ADAD72855CE2B46A0003AB3545B381EFE2EB1BC122E683589B04DF30801373DFC348487F43F9A426788DEE98619BA484BB6DE109299E41FE0CCB902F3F381ECC35CCA2216337CB1AF741230BF0FD9905B848D707B05A2FCA86797862B8E7CC41718213BCA37A0F6488F762EC37F43E29DA241EA39CC5020301000102818024E4BAA1A8AE7692B5A1A905E3DB956B0E94D0DA18F6131B03FEEF13AE7E1F2D1987A657C9242ECE28EB8C96E30D63A3B31CACA850BC78982195B57F3E2564C98FF63F402BBFC155AFC34BF6C53AD9E003CADA0A203CFC7CCDB0A2842F3A5E9508CB46716511545CF2855B661F78D68C3C3EC639D9DBA7E0BFFC7643818057A1024100FAC8E61E234EBF1D174895E4F25B757A77DC02A9BBC33C764DE73F8ABFC5DB5F34A5C56B4F501663639F5DA0B49B381A694F8D2D07A7CBB6CDE21065F2F1C18902410097483E695779B8F68FCEA1DD880C9D87626BD9AA76B8E6961A602ABEB8F5F3EEBC6FE922B12A767BD3D872D1CEDE0AA713EB5D08B2240E66A5400C6629C05E5D0241008D784B27F12EF8EC8637F226E6F8E4FAA326BF71D473BC65D8687D15DE3CD5158DF37DBC9D4F4671E6BEFDE82C39EB9A2A922FC7992BF4E5389B3038F2A5A25102401F1E6C402D0F4BDDE41D042CD6B4899EF4BEECAA64FB89EB2C87C5A32FD6E013A6CD7A6E79751BA443228E13DC72CE4C2A0BCB3A63B28907D24C4780A86BFABD02403CBD527CB41B5C569BCB0E2F1F540D90DA736E9F0586156E4404E556F05C6A51280695F1555DAB723A66177FDF125BE7105BAB2BF986B9B1D67A4223CDD66C76";

        String sign = sign(params, hexPriKey);
        System.out.println("SIGN = " + sign);
    }

    @Test
    public void verify(){
        Map<String, String> params = new HashMap<>();
        params.put("amount", "100");
        params.put("currency", "CNY");
        params.put("orderId", "20250814123456");

        // 下面三行换成真实数据
        String hexSign   = "7AE72D5AA0A582E866E2E9D158C814885F7C5E73B2A340FD44880C863B8F5A5B65963731FC28CE2DD3BD0B0C83B7C525D39261129361188FA87E05BDF0D856BAAB33157DFED73764F9FD0456F61C66182E11B5AD182D6B1F15D6171AC1C8B553DAE45203F226AB43D92287AA15633AD897CD831ADCE3B1EF4378FBB0623A3A36";
        String hexPubKey = "30819F300D06092A864886F70D010101050003818D003081890281810094334560592094246811ADAD72855CE2B46A0003AB3545B381EFE2EB1BC122E683589B04DF30801373DFC348487F43F9A426788DEE98619BA484BB6DE109299E41FE0CCB902F3F381ECC35CCA2216337CB1AF741230BF0FD9905B848D707B05A2FCA86797862B8E7CC41718213BCA37A0F6488F762EC37F43E29DA241EA39CC50203010001";

        boolean ok = verify(params, hexSign, hexPubKey);
        System.out.println("verify result = " + ok);
    }
    /**
     * 验签
     *
     * @param params    业务参数（Map）
     * @param hexSign   签名 SIGN（Hex 字符串）
     * @param hexPubKey 公钥（X.509 格式，Hex 字符串）
     * @return true 验签通过；false 失败
     */
    public static boolean verify(Map<String, String> params,
                                 String hexSign,
                                 String hexPubKey) {
        try {
            /* 1. 字段名排序 */
            List<String> keys = new ArrayList<>(params.keySet());
            Collections.sort(keys);

            /* 2. 构造 PLAIN：key1=value1&key2=value2...，UTF-8 编码 */
            StringBuilder plain = new StringBuilder();
            for (int i = 0; i < keys.size(); i++) {
                String k = keys.get(i);
                String v = params.get(k);
                plain.append(k).append('=').append(v);
                if (i < keys.size() - 1) {
                    plain.append('&');
                }
            }
            byte[] plainBytes = plain.toString().getBytes(StandardCharsets.UTF_8);

            /* 3. Hex → byte[] */
            byte[] signBytes = hexToBytes(hexSign);
            byte[] pubKeyBytes = hexToBytes(hexPubKey);

            /* 4. 公钥装载 */
            X509EncodedKeySpec keySpec = new X509EncodedKeySpec(pubKeyBytes);
            PublicKey publicKey = KeyFactory.getInstance("RSA")
                    .generatePublic(keySpec);

            /* 5. 验签 */
            Signature sig = Signature.getInstance("SHA1withRSA");
            sig.initVerify(publicKey);
            sig.update(plainBytes);
            return sig.verify(signBytes);

        } catch (Exception e) {
            return false;   // 任何异常都算验签失败
        }
    }
    /**
     * 按规则生成签名 SIGN（Hex）
     *
     * @param params     业务参数（Map）
     * @param hexPriKey  PKCS#8 私钥，16 进制字符串
     * @return 签名的 Hex 字符串（大写，无空格）
     */
    public String sign(Map<String, String> params, String hexPriKey) {
        try {
            /* 1. 字段名按字母表升序排序 */
            List<String> keys = new ArrayList<>(params.keySet());
            Collections.sort(keys);

            /* 2. 构造 PLAIN：key1=value1&key2=value2...，UTF-8 编码 */
            StringBuilder plain = new StringBuilder();
            for (int i = 0; i < keys.size(); i++) {
                String k = keys.get(i);
                String v = params.get(k);
                plain.append(k).append('=').append(v);
                if (i < keys.size() - 1) {
                    plain.append('&');
                }
            }
            byte[] plainBytes = plain.toString().getBytes(StandardCharsets.UTF_8);

            /* 3. RSA SHA1WithRSA 签名 */
            byte[] priKeyBytes = hexToBytes(hexPriKey);
            PKCS8EncodedKeySpec keySpec = new PKCS8EncodedKeySpec(priKeyBytes);
            PrivateKey privateKey = KeyFactory.getInstance("RSA")
                    .generatePrivate(keySpec);

            Signature sig = Signature.getInstance("SHA1withRSA");
            sig.initSign(privateKey);
            sig.update(plainBytes);
            byte[] crypto = sig.sign();

            /* 4. Hex 输出 */
            return bytesToHex(crypto);

        } catch (Exception e) {
            throw new RuntimeException("签名失败", e);
        }
    }

    /* ---------------- 工具方法 ---------------- */

    /** 16 进制字符串 → byte[] */
    private static byte[] hexToBytes(String hex) {
        if (hex == null || hex.length() % 2 != 0)
            throw new IllegalArgumentException("非法16进制字符串");
        byte[] out = new byte[hex.length() / 2];
        for (int i = 0; i < out.length; i++) {
            int idx = i * 2;
            out[i] = (byte) Integer.parseInt(hex.substring(idx, idx + 2), 16);
        }
        return out;
    }

}
