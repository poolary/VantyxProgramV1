namespace ECommerce.Validators
{
    public class CnpjValidator
    {
        public bool IsAValidCnpj(string cnpj)
        {
            int[] multiplier1 = new int[12] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplier2 = new int[13] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            cnpj.Trim().Replace("-", "").Replace(".", "").Replace("/", "");
            if (cnpj.Length != 14)
                return false;

            for (int x = 0; x < 12; x++)
                if (x.ToString().PadLeft(14, char.Parse(x.ToString())) == cnpj)
                    return false;

            string tempCnpj = cnpj.Substring(0, 12); // 0 a 12 pq os dois ultimos digitos não vão aq, temp de temporario
            int soma = 0;

            for (int y = 0; y < tempCnpj.Length; y++)
                soma += int.Parse(tempCnpj[y].ToString()) * multiplier1[y];

            int resto = soma % 11;
            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;

            string digito = resto.ToString();

            tempCnpj = tempCnpj + digito;
            soma = 0;

            for (int y = 0; y < 13; y++)
                soma += int.Parse(tempCnpj[y].ToString()) * multiplier2[y];

            resto = soma % 11;
            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;

            digito = digito + resto.ToString();
            return cnpj.EndsWith(digito);
        }
    }
}
