namespace CheckFix;

/// <summary>Compatibility wrapper that presents notes in the shared entry form.</summary>
public class IssueNoteForm : EntryDialogForm
{
    public string Note => Value("note");

    public IssueNoteForm() : this("Enter a note:", "Add note | CheckFix") { }

    public IssueNoteForm(string prompt, string title)
    {
        Configure(title, new EntryField("note", prompt, "multiline"));
    }
}
