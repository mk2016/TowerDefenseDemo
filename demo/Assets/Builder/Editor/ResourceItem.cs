using System.Collections;
using System.IO;

namespace USDK.Unity.Editor
{
    public interface IResourceItem {
        string GetOriginalPath();
        string[] GetFiles();
    }

    public class DirResourceItem: IResourceItem
    {
        private const string SEARCH_PATTERN = "*.*";
        private const SearchOption SEARCH_OPTION = SearchOption.AllDirectories;
        private readonly string path;
        public DirResourceItem(string path) {
            this.path = path;
        }
        
        public string GetOriginalPath()
        {
            return path;
        }

        public string[] GetFiles() {
            return Directory.GetFiles(path, SEARCH_PATTERN, SEARCH_OPTION);
        }
    }

    public class FileResourceItem: IResourceItem {
        private readonly string path;
        public FileResourceItem(string path)
        {
            this.path = path;
        }

        public string GetOriginalPath()
        {
            return path;
        }
        
        public string[] GetFiles() {
            return new[]{path};
        }
    }
}