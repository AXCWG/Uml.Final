using fNbt;

namespace Uml.UnitTest;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void TestMethod1()
    {
        var file = new NbtFile();
        file.LoadFromFile("level.dat");
        var root = file.RootTag["Data"]?.TagType is NbtTagType.Compound ? (NbtCompound)file.RootTag["Data"]! : throw new Exception(); 
        foreach (var nbtTag in root)
        {
            Console.WriteLine(nbtTag.Name + " - " + nbtTag.TagType switch
            {
                NbtTagType.Unknown => throw new Exception(),
                NbtTagType.End => throw new Exception(),
                NbtTagType.Byte => ((NbtByte)nbtTag).Value,
                NbtTagType.Short => ((NbtShort)nbtTag).Value,
                NbtTagType.Int => ((NbtInt)nbtTag).Value,
                NbtTagType.Long =>  ((NbtLong)nbtTag).Value,
                NbtTagType.Float =>  ((NbtFloat)nbtTag).Value,
                NbtTagType.Double =>   ((NbtDouble)nbtTag).Value,
                NbtTagType.ByteArray =>   ((NbtByteArray)nbtTag).Value,
                NbtTagType.String =>  ((NbtString)nbtTag).Value,
                NbtTagType.List => "",
                NbtTagType.Compound => "",
                NbtTagType.IntArray => ((NbtIntArray)nbtTag).Value,
                NbtTagType.LongArray =>  ((NbtLongArray)nbtTag).Value,
                _ => throw new ArgumentOutOfRangeException()
            });
        }
    }
}