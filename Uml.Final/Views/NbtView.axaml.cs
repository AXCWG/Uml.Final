using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using fNbt;
using Uml.Final.ViewModels;

namespace Uml.Final.Views;

public partial class NbtView : UserControl
{
    public NbtView()
    {
        InitializeComponent();
    }


    private async void Button_OnClick_LoadFile(object? sender, RoutedEventArgs e)
    {
        var context = (NbtViewViewModel)(DataContext ??
                                         throw new AccessViolationException("DataContext is not desired type. "));
        var datFileType = new FilePickerFileType("NBT File (*.nbt, *.dat)")
        {
            Patterns = ["*.nbt",  "*.dat"]
        };
        var storageProvider = TopLevel.GetTopLevel(this)?.StorageProvider;
        var file = await (storageProvider?.OpenFilePickerAsync(new()
        {
            Title = "Load NBT File",
            SuggestedFileType = datFileType,
            SuggestedStartLocation =await storageProvider.TryGetFolderFromPathAsync(Directory.GetCurrentDirectory()),
            AllowMultiple = false,
            FileTypeFilter = [datFileType]
        }) ?? throw new NullReferenceException());
        if (file.Count == 0)
        {
            return; 
        }
        
        context.MainNbt = new()
        {
            Nbt = new NbtFile(file[0].Path.AbsolutePath),
            FileName = file[0].Path.AbsolutePath,
            CompressionType = NbtCompression.AutoDetect
        };
        

    }
}

public static class NbtCompoundExtension
{
    extension(NbtCompound ext)
    {
        public IEnumerable<NbtTag> GetOrdered => ext.OrderBy(i => i.Name);
    }
}