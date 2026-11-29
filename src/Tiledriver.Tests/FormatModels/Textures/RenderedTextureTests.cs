using Shouldly;
using SkiaSharp;
using Tiledriver.FormatModels.Textures;

namespace Tiledriver.Tests.FormatModels.Textures;

public sealed class RenderedTextureTests
{
	[Test]
	public void ShouldRenderTextureToStream()
	{
		using var stream = new MemoryStream();
		var texture = new RenderedTexture(BackgroundColor: SKColors.White, Text: "Test");
		texture.RenderTo(stream);
		stream.Length.ShouldBeGreaterThan(0);
	}
}
