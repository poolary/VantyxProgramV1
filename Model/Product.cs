using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Model
{
    public class Product
    {
        public long Id { get; init; }
        public Guid Pid { get; init; } // Product Identify
        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public bool Status { get; set; }
        public string TipoDoProduto { get; private set; } // Cloud, Host, Programação 

        public Product(string _Nome, string _Descricao, string _TipoDeProduto) 
        {
            Nome = _Nome; Descricao = _Descricao; TipoDoProduto = _TipoDeProduto; Status = false;
        }
    }
}