using Microsoft.AspNetCore.Mvc;
using AlMabarratDonationWebApp.Application.DTO;
using AlMabarratDonationWebApp.Application.Services;

public class ContactController : Controller
{
    private readonly ContactService _service;

    public ContactController(ContactService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(); 
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactCreateDto contactDto)
    {
        if (!ModelState.IsValid)
        {
            return View(contactDto);
        }

        await _service.CreateAsync(contactDto);
        TempData["Success"] = "Message sent successfully!";
        return RedirectToAction("Index");
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(ContactCreateDto dto)
    {
        if (ModelState.IsValid)
        {
            await _service.CreateAsync(dto);
            TempData["SuccessMessage"] = "Your message has been sent successfully.";
            return RedirectToAction("Index");
        }

        return View("Index", dto); // Redisplay form with validation messages
    }


}
