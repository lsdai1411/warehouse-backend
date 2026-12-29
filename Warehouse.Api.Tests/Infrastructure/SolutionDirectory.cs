namespace Warehouse.Api.Tests.Infrastructure;

public static class SolutionDirectory
{
    public static string Path { get; } = Find();

    private static string Find()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(System.IO.Path.Combine(dir.FullName, "Warehouse.slnx")))
                return dir.FullName;
        }

        throw new InvalidOperationException("Không tìm thấy Warehouse.slnx.");
    }
}
