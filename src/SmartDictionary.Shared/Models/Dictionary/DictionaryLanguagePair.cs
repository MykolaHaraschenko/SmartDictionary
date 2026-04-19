using System.ComponentModel.DataAnnotations;

namespace SmartDictionary.Shared.Models.Dictionary;

public sealed class DictionaryLanguagePair
{
    [Required(ErrorMessage = "Select the language you are learning from.")]
    public string SourceLanguage { get; set; } = "English";

    [Required(ErrorMessage = "Select the translation language.")]
    public string TargetLanguage { get; set; } = "Deutsch";
}
