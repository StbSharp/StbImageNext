using StbImageNext.Tests.Utility;
using System.Reflection;
using System.Text;
using Xunit;

namespace StbImageNext.Tests;

public class HdrDecodeTests
{
	private static readonly Assembly _assembly = typeof(HdrDecodeTests).Assembly;

	[Theory]
	[InlineData("sample_1280×853.hdr", 1280, 853, ColorComponents.RedGreenBlue)]
	public void Load(string filename, int width, int height, ColorComponents colorComponents)
	{
		ImageResult result = null;
		using (var stream = _assembly.OpenResourceStream(filename))
		{
			result = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
		}

		Assert.NotNull(result);
		Assert.Equal(width, result.Width);
		Assert.Equal(height, result.Height);
		Assert.Equal(ColorComponents.RedGreenBlueAlpha, result.Comp);
		Assert.Equal(colorComponents, result.SourceComp);
		Assert.NotNull(result.Data);
		Assert.Equal(result.Width * result.Height * 4, result.Data.Length);
	}

	[Theory]
	[InlineData("sample_1280×853.hdr", 1280, 853, ColorComponents.RedGreenBlue)]
	public void LoadHdr(string filename, int width, int height, ColorComponents colorComponents)
	{
		ImageResultFloat result = null;
		using (var stream = _assembly.OpenResourceStream(filename))
		{
			result = ImageResultFloat.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
		}

		Assert.NotNull(result);
		Assert.Equal(width, result.Width);
		Assert.Equal(height, result.Height);
		Assert.Equal(ColorComponents.RedGreenBlueAlpha, result.Comp);
		Assert.Equal(colorComponents, result.SourceComp);
		Assert.NotNull(result.Data);
		Assert.Equal(result.Width * result.Height * 4, result.Data.Length);
	}

	[Fact]
	public void LoadHdrFlat()
	{
		var header = Encoding.ASCII.GetBytes("#?RADIANCE\nFORMAT=32-bit_rle_rgbe\n\n-Y 2 +X 3\n");
		byte[] pixels =
		[
			0x80, 0x00, 0x00, 0x81, 0x00, 0x80, 0x00, 0x81, 0x00, 0x00, 0x80, 0x81,
			0x50, 0x1c, 0x01, 0x7c, 0x0a, 0x28, 0x5a, 0x7f, 0x0a, 0x0a, 0x0a, 0x80,
		];

		var result = ImageResultFloat.FromMemory([.. header, .. pixels]);

		float[] expected =
		[
			1, 0, 0, 0, 1, 0, 0, 0, 1,
			0.01953125f, 0.0068359375f, 0.000244140625f, 0.01953125f, 0.078125f, 0.17578125f, 0.0390625f, 0.0390625f, 0.0390625f,
		];
		Assert.Equal(expected, result.Data);
	}
}
