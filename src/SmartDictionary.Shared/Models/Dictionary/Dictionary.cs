using System.ComponentModel.DataAnnotations;
using SmartDictionary.Shared.Models.Dictionary;

public class Dictionary
{
    public Guid Id { get; init; } = Guid.NewGuid();

    [Required(ErrorMessage = "Add a dictionary name.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Name should be between 3 and 80 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(320, ErrorMessage = "Description should be up to 320 characters.")]
    public string Description { get; set; } = string.Empty;

    public DictionaryLanguagePair Languages { get; set; } = new();

    public DictionaryMetadata Metadata { get; set; } = new();

    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}