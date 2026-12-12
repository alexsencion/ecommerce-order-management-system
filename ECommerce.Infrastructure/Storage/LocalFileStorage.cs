using ECommerce.Application.Common;
using ECommerce.Application.Services;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Storage
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly string _root;

        public LocalFileStorage(IOptions<FileStorageSettings> options)
        {
            _root = Path.GetFullPath(options.Value.RootPath);
            Directory.CreateDirectory(_root);
        }

        public Task DeleteAsync(string path, CancellationToken ct = default)
        {
            var full = Resolve(path);
            if (File.Exists(full)) File.Delete(full);
            return Task.CompletedTask;
        }

        public async Task<byte[]?> ReadAsync(string path, CancellationToken ct = default)
        {
            var full = Resolve(path);
            return File.Exists(full) ? await File.ReadAllBytesAsync(full, ct) : null;
        }

        public async Task SaveAsync(string path, byte[] content, CancellationToken ct = default)
        {
            var full = Resolve(path);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            await File.WriteAllBytesAsync(full, content, ct);
        }

        private string Resolve(string relativePath)
        {
            var full = Path.GetFullPath(Path.Combine(_root, relativePath));
            if (!full.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                throw new InvalidOperationException("Path escapes the storage root.");
            return full;
        }
    }
}
