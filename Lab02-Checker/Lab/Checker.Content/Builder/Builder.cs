using Microsoft.Xna.Framework.Content.Pipeline;
using MonoGame.Framework.Content.Pipeline.Builder;

// BuildContent.targets supplies the asset folder, platform and output paths.
var builder = new Builder();
if (args.Length == 0)
{
    Console.Error.WriteLine("Build the Checker game project to build its content.");
    return 1;
}
builder.Run(args);
return builder.FailedToBuild > 0 ? 1 : 0;

public class Builder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        // The two images are supplied for Lab 2.
        // No changes to this file are required for the lab.
        content.Include("Chip.png");
        content.Include("Horse.png");

        return content;
    }
}
