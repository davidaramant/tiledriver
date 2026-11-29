using System.Threading.Tasks;
using Tiledriver.FormatModels.Wad;

namespace Tiledriver.Tests.FormatModels.Wad;

public sealed class LumpNameTests
{
	[Test]
	[Arguments("EXCESSIVE_LENGTH")]
	[Arguments("naive\u00ef")]
	[Arguments("A\0B")]
	public void ShouldRejectInvalidNames(string name)
	{
		Assert.Throws<ArgumentException>(() => new LumpName(name));
	}

	[Test]
	[Arguments("")]
	[Arguments("lower")]
	[Arguments("SPACE ")]
	[Arguments("MiXeD")]
	[Arguments("!@#$%^&*")]
	public async Task ShouldAcceptAsciiNamesAllowedBySpec(string name)
	{
		var actual = new LumpName(name);

		await Assert.That(actual.ToString()).IsEqualTo(name);
	}
}
