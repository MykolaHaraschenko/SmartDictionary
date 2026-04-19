using System.ComponentModel.DataAnnotations;
using SmartDictionary.Shared.Enums;
using SmartDictionary.Shared.Models.Dictionary;

namespace SmartDictionary.Web.Models;

public sealed class CreateDictionaryFormModel
{
    [Required(ErrorMessage = "Add a dictionary name.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Name should be between 3 and 80 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(320, ErrorMessage = "Description should be up to 320 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Select the language you are learning from.")]
    public string SourceLanguage { get; set; } = "English";

    [Required(ErrorMessage = "Select the translation language.")]
    public string TargetLanguage { get; set; } = "Ukrainian";

    [Required(ErrorMessage = "Add a topic for the dictionary.")]
    [StringLength(60, ErrorMessage = "Topic should be up to 60 characters.")]
    public string Topic { get; set; } = string.Empty;

    public DictionaryVisibility Visibility { get; set; } = DictionaryVisibility.Private;

    [Range(5, 100, ErrorMessage = "Daily goal should be between 5 and 100 words.")]
    public int DailyGoal { get; set; } = 12;

    [StringLength(160, ErrorMessage = "Learning goal should be up to 160 characters.")]
    public string Goal { get; set; } = string.Empty;

    [StringLength(120, ErrorMessage = "Tags should be up to 120 characters.")]
    public string Tags { get; set; } = string.Empty;

    public bool GenerateTranslations { get; set; } = true;

    public bool GenerateExamples { get; set; } = true;

    public bool GenerateAssociations { get; set; }

    public Dictionary ToDictionary()
    {
        return new Dictionary
        {
            Name = Name.Trim(),
            Description = Description.Trim(),
            Languages = new DictionaryLanguagePair
            {
                SourceLanguage = SourceLanguage,
                TargetLanguage = TargetLanguage
            },
            Metadata = new DictionaryMetadata
            {
                Topic = Topic.Trim(),
                Visibility = Visibility,
                Tags = Tags
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList()
            },
        };
    }
}