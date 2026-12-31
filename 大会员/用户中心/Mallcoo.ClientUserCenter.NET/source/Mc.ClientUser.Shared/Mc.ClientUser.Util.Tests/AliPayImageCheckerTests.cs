using Mc.ClientUser.Util.AliPay;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayImageCheckerTests
{
    [Fact]
    public void Validate_accepts_png_with_enough_pixels()
    {
        AliPayImageChecker.Validate(Png(1020, 643)).ShouldBeNull();
    }

    [Fact]
    public void Validate_rejects_small_png()
    {
        AliPayImageChecker.Validate(Png(100, 100)).ShouldNotBeNull();
    }

    [Fact]
    public void Validate_rejects_gif_header()
    {
        var gif = new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 };
        AliPayImageChecker.Validate(gif).ShouldNotBeNull();
    }

    [Theory]
    [InlineData(0xC0)]
    [InlineData(0xC1)]
    [InlineData(0xC2)]
    public void Validate_accepts_jpeg_sof_with_enough_pixels(byte sof)
    {
        AliPayImageChecker.Validate(Jpeg(sof, 1020, 643)).ShouldBeNull();
    }

    [Fact]
    public void Validate_accepts_jpeg_when_restart_marker_precedes_sof()
    {
        var jpeg = Jpeg(0xC0, 1020, 643);
        var withRestart = new byte[jpeg.Length + 2];
        withRestart[0] = 0xFF;
        withRestart[1] = 0xD8;
        withRestart[2] = 0xFF;
        withRestart[3] = 0xD0;
        Array.Copy(jpeg, 2, withRestart, 4, jpeg.Length - 2);
        AliPayImageChecker.Validate(withRestart).ShouldBeNull();
    }

    private static byte[] Png(int width, int height)
    {
        var bytes = new byte[24];
        bytes[0] = 0x89; bytes[1] = 0x50; bytes[2] = 0x4E; bytes[3] = 0x47;
        bytes[16] = (byte)(width >> 24);
        bytes[17] = (byte)(width >> 16);
        bytes[18] = (byte)(width >> 8);
        bytes[19] = (byte)width;
        bytes[20] = (byte)(height >> 24);
        bytes[21] = (byte)(height >> 16);
        bytes[22] = (byte)(height >> 8);
        bytes[23] = (byte)height;
        return bytes;
    }

    private static byte[] Jpeg(byte sof, int width, int height)
    {
        var bytes = new byte[12];
        bytes[0] = 0xFF;
        bytes[1] = 0xD8;
        bytes[2] = 0xFF;
        bytes[3] = sof;
        bytes[4] = 0x00;
        bytes[5] = 0x0B;
        bytes[7] = (byte)(height >> 8);
        bytes[8] = (byte)height;
        bytes[9] = (byte)(width >> 8);
        bytes[10] = (byte)width;
        return bytes;
    }
}
