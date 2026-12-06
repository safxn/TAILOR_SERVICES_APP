using DomainLayer;
using DomainLayer.Common;
using DomainLayer.Dtos.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.ComponentModel.DataAnnotations;

namespace TAILOR_SERVICES_APP.Areas.Customers.Pages
{
    public sealed class NewModel(ILogger<NewModel> logger,
      ICustomerRepository repository) : PageModel
    {
        private readonly ILogger<NewModel> _logger = logger;
        private readonly ICustomerRepository _repository = repository;

        [BindProperty]                                          
        public InputModel Input { get; set; } = null!;

        public sealed class InputModel : InputVersionField      
        {
            public string? Id { get; set; }

            [Display(Name = "Name"), RequiredField]
            public string Name { get; set; } = default!;

            [Display(Name = "Phone"), RequiredField, PhoneField]
            public string Phone { get; set; } = default!;

            [Display(Name = "Address")]
            public string? Address { get; set; }

            [Display(Name = "Notes")]
            public string? Notes { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(string? id, CancellationToken cancellationToken)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(id))
                {
                    var getStatus = await _repository.GetByIdAsync(id, cancellationToken);
                    if (!getStatus.Succeeded)                   
                        return Redirect("/customers");

                    var result = getStatus.Value;
                    if (!getStatus.Succeeded || result is null)
                        return Redirect("/customers");
                    Input = new()
                    {
                        Id = id,
                        Name = result.Name,
                        Phone = result.Phone,
                        Address = result.Address, 
                        Notes = result.Notes,
                        ConcurrencyToken = result.ConcurrencyToken
                    };
                }
                else
                {
                    Input = new();
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                if (ex.Message != "A task was canceled.")
                    System.Diagnostics.Debugger.Break();
                System.Diagnostics.Debug.WriteLine(ex.Message);
#endif
                _logger.Error(ex);
                return Redirect("/users");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? id, CancellationToken cancellationToken)
        {
            try
            {
                if (!ModelState.IsValid)
                    return new JsonResult(ModelState.ToOperationResult());

                if (string.IsNullOrWhiteSpace(id))
                {
                    CustomerCreateDto dataObject = new()
                    {
                        Name = Input.Name,
                        Phone = Input.Phone,
                        Address = Input.Address,
                        Notes = Input.Notes
                    };
                    return new JsonResult(await _repository.CreateAsync(dataObject, cancellationToken));
                }
                else
                {
                    CustomerUpdateDto dataObject = new()
                    {
                        Id = id,
                        Name = Input.Name,
                        Phone = Input.Phone,
                        Address = Input.Address,
                        Notes = Input.Notes          
                    };
                    return new JsonResult(await _repository.UpdateAsync(dataObject, id, cancellationToken));
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                if (ex.Message != "A task was canceled.")
                    System.Diagnostics.Debugger.Break();
                System.Diagnostics.Debug.WriteLine(ex.Message);
#endif
                _logger.Error(ex);
                return new JsonResult(OperationResult.Fail(SystemMessage.ServerError));
            }
        }
    }
}