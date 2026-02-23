using System.Collections.Generic;
using Elsa.Services;

namespace Elsa.Activities.Startup.Services
{
    public class StartupBookmarkProvider : BookmarkProvider<NullBookmark, Activities.Startup>
    {
        public override IEnumerable<BookmarkResult> GetBookmarks(BookmarkProviderContext<Activities.Startup> context)
        {
            yield return Result(new NullBookmark());
        }
    }
}
