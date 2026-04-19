using System.ComponentModel.DataAnnotations;
using SmartDictionary.Shared.Enums;

namespace SmartDictionary.Shared.Models.Dictionary;

public sealed class DictionaryMetadata
{
    [Required(ErrorMessage = "Add a topic for the dictionary.")]
    [StringLength(60, ErrorMessage = "Topic should be up to 60 characters.")]
    public string Topic { get; set; } = string.Empty;

    public DictionaryVisibility Visibility { get; set; } = DictionaryVisibility.Private;

    public List<string> Tags { get; set; } = [];
}
