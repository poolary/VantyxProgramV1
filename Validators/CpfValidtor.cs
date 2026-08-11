using Microsoft.OpenApi;
using System.Security.AccessControl;

namespace ECommerce.Validators;


public class CpfValidtor
{
    public bool IsAValidCpf(string cpf) 
    {
        int[] multiplier1 = new int[9] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] multiplier2 = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

        cpf = cpf.Trim().Replace("-", "").Replace(".", "");
        if (cpf.Length != 11) 
            return false;

        for (int x = 0; x < 10; x++)
            if (x.ToString().PadLeft(11, char.Parse(x.ToString())) == cpf)
                return false;

        string tempCpf = cpf.Substring(0, 9); // 0 a 9 pq os dois ultimos digitos não vão aq, temp de temporario
        int soma = 0;

        for (int y = 0; y < tempCpf.Length; y++)
            soma += int.Parse(tempCpf[y].ToString()) * multiplier1[y];

        int resto = soma % 11;
        if (resto < 2)
            resto = 0;
        else
            resto = 11 - resto;

        string digito = resto.ToString();

        tempCpf = tempCpf + digito;
        soma = 0;

        for (int y = 0; y < 10; y++)
            soma += int.Parse(tempCpf[y].ToString()) * multiplier2[y];

        resto = soma % 11;
        if (resto < 2)
            resto = 0;
        else
            resto = 11 - resto;

        digito = digito + resto.ToString();
        return cpf.EndsWith(digito);
    }
}
