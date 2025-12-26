using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    [BindProperty]
    public int Numero1 { get; set; }

    [BindProperty]
    public int Numero2 { get; set; }

    public int? Resultado { get; set; }

    public void OnPost(string Operacion)
    {
        if (Operacion == "sumar")
        {
            Resultado = Numero1 + Numero2;
        }
        else if (Operacion == "restar")
        {
            Resultado = Numero1 - Numero2;
        }
    }
}