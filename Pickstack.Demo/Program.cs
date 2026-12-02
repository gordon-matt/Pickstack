using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Pickstack;
using Pickstack.Demo;
using Pickstack.FileManager.elFinder;
using Pickstack.FileManager.ResponsiveFileManager;
using Pickstack.FileManager.WebFilez;
using Pickstack.RichTextEditor.CkEditor;
using Pickstack.RichTextEditor.Froala;
using Pickstack.RichTextEditor.Froala5;
using Pickstack.RichTextEditor.TinyMce;
using Pickstack.RichTextEditor.TinyMce5;
using Pickstack.RichTextEditor.TinyMce6;
using Pickstack.RichTextEditor.TinyMce7;
using Pickstack.RichTextEditor.TinyMce8;
using WebFilez.Plugins.Video;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var cultures = DemoCultures.All.Select(name => new CultureInfo(name)).ToList();
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = cultures;
    options.SupportedUICultures = cultures;
    options.RequestCultureProviders = [new CookieRequestCultureProvider()];
});

var stack = builder.Configuration.GetSection("Pickstack");
var pickstack = builder.Services.AddPickstack(builder.Configuration);

pickstack = stack["FileManager"] switch
{
    ResponsiveFileManagerAdapter.Key => pickstack
        .AddResponsiveFileManager(fileManager => fileManager
            .Server(server => server.MaxSizeUpload = 16)),

    WebFilezFileManager.Key => pickstack
        .AddWebFilez(fileManager => fileManager.WithTheme("light"))
        .AddVideo(video => video.DownloadIfMissing = true)
        .Pickstack,

    null or "" or ElFinderFileManager.Key => pickstack.AddElFinder(fileManager => fileManager
        .DisableCommands("extract", "archive")
        .WithVideoThumbnails()),

    var name => throw new InvalidOperationException(
        $"Unknown Pickstack file manager '{name}'. Use '{ElFinderFileManager.Key}', '{ResponsiveFileManagerAdapter.Key}', or '{WebFilezFileManager.Key}'.")
};

static void tinymce(TinyMceOptions editor)
{
    editor
    .AddPlugins("codesample", "charmap")
    .WithToolbar("undo redo | bold italic underline | alignleft aligncenter alignright | bullist numlist | link image media charmap codesample | code");
}

pickstack = stack["RichTextEditor"] switch
{
    CkEditorEditor.Key => pickstack
        .AddCkEditor(editor => editor
        .WithoutPlugins("elementspath")),

    FroalaEditor.Key or Froala5ServiceCollectionExtensions.Key => pickstack
        .AddFroala5(editor => editor
            .AddPlugins("codeSnippet")
            .AddToolbarButtons("codeSnippet")),

    TinyMce5ServiceCollectionExtensions.Key => pickstack.AddTinyMce5(tinymce),
    TinyMce6ServiceCollectionExtensions.Key => pickstack.AddTinyMce6(tinymce),
    TinyMce7ServiceCollectionExtensions.Key => pickstack.AddTinyMce7(tinymce),
    null or "" or TinyMceEditor.Key or TinyMce8ServiceCollectionExtensions.Key => pickstack.AddTinyMce8(tinymce),

    var name => throw new InvalidOperationException(
        $"Unknown Pickstack rich text editor '{name}'. Use '{TinyMce5ServiceCollectionExtensions.Key}', '{TinyMce6ServiceCollectionExtensions.Key}', '{TinyMce7ServiceCollectionExtensions.Key}', '{TinyMce8ServiceCollectionExtensions.Key}', '{Froala5ServiceCollectionExtensions.Key}', or '{CkEditorEditor.Key}'.")
};

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRequestLocalization();
app.UsePickstack();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();