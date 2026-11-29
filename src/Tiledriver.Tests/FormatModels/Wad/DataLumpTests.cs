using System.Threading.Tasks;
using Tiledriver.FormatModels.Wad;

namespace Tiledriver.Tests.FormatModels.Wad;

public sealed class DataLumpTests
{
	[Test]
	public async Task ShouldCaptureBytesFromStream()
	{
		using var stream = new MemoryStream([1, 2, 3, 4]);

		var lump = DataLump.FromStream("DATA", stream);

		using var output = new MemoryStream();
		lump.WriteTo(output);
		await Assert.That(output.ToArray()).IsEquivalentTo(new byte[] { 1, 2, 3, 4 });
	}
}
