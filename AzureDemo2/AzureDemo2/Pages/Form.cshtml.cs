using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AzureDemo2.Pages
{
    public class FormModel : PageModel
    {
        public string firstname = "";
        public string lastname = "";
        public int age = 0;
        public string likes = "";
        public bool ShowResults = false;

        public void OnPost()
        {
            // Retrieve form data
            ShowResults = true;
            firstname = Request.Form["firstname"];
            lastname = Request.Form["lastname"];
            age = Convert.ToInt32(Request.Form["age"]);
            likes = Request.Form["likes"];
        }
    }
}
