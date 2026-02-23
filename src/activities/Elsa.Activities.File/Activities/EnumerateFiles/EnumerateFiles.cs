using Elsa.ActivityResults;
using Elsa.Attributes;
using Elsa.Services;
using Elsa.Services.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
#if NETSTANDARD2_0
using MatchCasing = Elsa.Activities.File.MatchCasing;
#else
using MatchCasing = System.IO.MatchCasing;
#endif

// ReSharper disable once CheckNamespace
namespace Elsa.Activities.File
{
    [Action(Category = "File",
        Description = "Enumerates files in a given folder",
        Outcomes = new[] { OutcomeNames.Done })]
    public class EnumerateFiles : Activity
    {
        [Required]
        [ActivityInput(Hint = "Path of the folder to enumerate files.")]
        public string Path { get; set; } = default!;

        [ActivityInput(Hint = "Pattern for files to return.")]
        public string? Pattern { get; set; }

        [ActivityInput(Hint = "Ignore inaccessible files.", Label = "Ignore Inaccessible", DefaultValue = true)]
        public bool IgnoreInaccessible { get; set; }

        [ActivityInput(Hint = "Set case sensitivity.", Label = "Match Casing", DefaultValue = MatchCasing.CaseInsensitive)]
        public MatchCasing MatchCasing { get; set; }

        [ActivityInput(Hint = "Return files from sub directories", Label = "Sub Directories", DefaultValue = false)]
        public bool SubDirectories { get; set; }

        [ActivityOutput(Hint = "List of files.")]
        public IEnumerable<string>? Files { get; set; }

        protected override IActivityExecutionResult OnExecute(ActivityExecutionContext context)
        {
            var pattern = string.IsNullOrWhiteSpace(Pattern) ? "*" : Pattern;

#if NETSTANDARD2_0
            Files = EnumerateFilesSafe(Path, pattern!, SubDirectories, IgnoreInaccessible).ToList();
#else
            var options = new EnumerationOptions
            {
                IgnoreInaccessible = IgnoreInaccessible,
                MatchCasing = MatchCasing,
                RecurseSubdirectories = SubDirectories
            };

            Files = Directory.EnumerateFiles(Path, pattern!, options).ToList();
#endif
            return Done(Files);
        }

#if NETSTANDARD2_0
        private static IEnumerable<string> EnumerateFilesSafe(string path, string pattern, bool recurseSubdirectories, bool ignoreInaccessible)
        {
            IEnumerable<string> files;

            try
            {
                files = Directory.EnumerateFiles(path, pattern, SearchOption.TopDirectoryOnly);
            }
            catch (UnauthorizedAccessException) when (ignoreInaccessible)
            {
                return Enumerable.Empty<string>();
            }

            if (!recurseSubdirectories)
                return files;

            IEnumerable<string> directories;

            try
            {
                directories = Directory.EnumerateDirectories(path);
            }
            catch (UnauthorizedAccessException) when (ignoreInaccessible)
            {
                return files;
            }

            return files.Concat(directories.SelectMany(directory => EnumerateFilesSafe(directory, pattern, true, ignoreInaccessible)));
        }
#endif
    }
}
