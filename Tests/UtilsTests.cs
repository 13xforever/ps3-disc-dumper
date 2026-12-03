using System;
using NUnit.Framework;
using Ps3DiscDumper.Utils;

namespace Tests;

[TestFixture]
public class UtilsTests
{
    [Test]
    public void HexExtensionsToByteArray()
    {
        var result = "ab01cd34ef56".ToByteArray();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.EquivalentTo([0xab, 0x01, 0xcd, 0x34, 0xef, 0x56]));
            Assert.That("".ToByteArray(), Is.Empty);
            Assert.That(() => "1".ToByteArray(), Throws.Exception.TypeOf<FormatException>());
        }
    }

    [Test]
    public void HexExtensionsToHexString()
    {
        byte[]? input = [0xab, 0x01, 0xcd, 0x34, 0xef, 0x56];
        Assert.That(input.ToHexString(), Is.EqualTo("ab01cd34ef56"));
        input = [];
        Assert.That(input.ToHexString(), Is.EqualTo(""));
        input = null;
        Assert.That(input.ToHexString(), Is.Null);
    }
}