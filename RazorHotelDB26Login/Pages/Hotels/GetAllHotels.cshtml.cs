using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorHotelDB26Login.Interfaces;
using RazorHotelDB26Login.Models;

namespace RazorHotelDB26Login.Pages.Hotels
{
    public class GetAllHotelsModel : PageModel
    {
        private IHotelServiceAsync _hotelService;

        public List<Hotel> Hotels { get; set; }

        public GetAllHotelsModel(IHotelServiceAsync hotelService)
        {
            _hotelService = hotelService;

        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> OnGetAsync()
        {
            //string UserName = HttpContext.Session.GetString("UserName");
            //if (UserName == null)
            //{
            //    return RedirectToPage("/Users/Login");
            //}
            try
            {
                Hotels = await _hotelService.GetAllHotelAsync();
            }
            catch (Exception ex)
            {
                Hotels = new List<Models.Hotel>();
                ViewData["ErrorMessage"] = ex.Message;
            }
            return Page();
        }
    }
}

