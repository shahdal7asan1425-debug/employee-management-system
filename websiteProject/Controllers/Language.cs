using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace websiteProject.Controllers
{
    public class Language : Controller
    {
        public IActionResult Change_Language(string culture,string return_URL)
        {

            Response.Cookies.Append(
                //تعطي اسم للكوكيز عشان يتخزن ع البراوزر
                CookieRequestCultureProvider.DefaultCookieName,
                 //مررلي اللغه الي بدي احتفظ فيها 
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
               new CookieOptions { Expires =DateTime.UtcNow.AddYears(1)} 
                );
            // رجعلو الترجمه عن نفس الصفحة )عنوان الصفحة الي هو فيها) 
            return LocalRedirect(return_URL ?? "/");
        }
    }
}
