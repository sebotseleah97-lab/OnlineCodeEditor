using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EditorModel : PageModel
{
    [BindProperty]
    public string Code { get; set; }

    public string Output { get; set; }

    public void OnGet()
    {
        Code = "// Start typing your C# code here";
    }

    public void OnPost()
    {
        Output = "You clicked RUN CODE successfully!";
    }
}
