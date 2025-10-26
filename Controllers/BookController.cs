using LibMgmt.Models;
using LibMgmt.Service;
using Microsoft.AspNetCore.Mvc;

namespace LibMgmt.Controllers
{

    public class BookController:Controller
    {
        private BookService _bookService;
        public BookController(BookService bookService)
        {
            _bookService=bookService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _bookService.GetAllBooksAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            return View(await _bookService.GetBookByID(id));
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
           if (!ModelState.IsValid)
                return View("Create", book);
           await _bookService.AddBookAsync(book);
           return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _bookService.DeleteBookAsync(id);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _bookService.GetBookByID(id));
        }

        [HttpPost]
        public async Task<IActionResult> Update(Book book)
        {
            if(!ModelState.IsValid)
                return View("Edit",book);
            await _bookService.UpdateBookAsync(book);
            return RedirectToAction("Index");
        }
    }
}
