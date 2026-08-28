using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml.Templates;
using CommunityToolkit.Mvvm.ComponentModel;
using fNbt;

namespace Uml.Final.ViewModels;

public partial class NbtViewViewModel : ViewModelBase
{
    [ObservableProperty] public partial NbtInstanceType? MainNbt { get; set; }

    partial void OnMainNbtChanged(NbtInstanceType? oldValue, NbtInstanceType? newValue)
    {
        Console.WriteLine("Nbt Loaded. ");
        if (oldValue is null)
        {
            return; 
        }
    }

    public void Save()
    {
        MainNbt?.Nbt.SaveToFile(MainNbt.FileName, MainNbt.CompressionType);
        
    }
    
}

public record NbtInstanceType
{
    public required NbtFile Nbt { get; init; }
    public required string FileName { get; init;  }
    public required NbtCompression CompressionType { get; init;  }
    public NbtCompound RootTag => Nbt.RootTag;
}

public class NbtView
{
    public NbtTag Tag { get; set; }

    public NbtView(NbtTag tag)
    {
        Tag = tag;
        if (tag is NbtCompound compound)
        {
            Children = compound.Select(i=>new NbtView(i)).OrderByDescending(i => i.Tag.TagType == NbtTagType.Compound).ThenBy(i=>i.Name);
        }
    }

    public string Name => Tag.Name ?? "(No name)"; 
    public IEnumerable<NbtView>? Children { get; }
    
}
