using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Anamaria_Falcusan_lab2.Data;
using Anamaria_Falcusan_lab2.Models;

namespace Anamaria_Falcusan_lab2.Pages.Publishers
{
    public class DetailsModel : PageModel
    {
        private readonly Anamaria_Falcusan_lab2.Data.Anamaria_Falcusan_lab2Context _context;

        public DetailsModel(Anamaria_Falcusan_lab2.Data.Anamaria_Falcusan_lab2Context context)
        {
            _context = context;
        }

        public Publisher Publisher { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var publisher = await _context.Publisher.FirstOrDefaultAsync(m => m.ID == id);
            if (publisher == null)
            {
                return NotFound();
            }
            else
            {
                Publisher = publisher;
            }
            return Page();
        }
    }
}
