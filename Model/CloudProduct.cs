using System;
using System.Collections.Generic;
using System.Text;
using ECommerce.Model;

namespace ECommerce.Model
{
    public class CloudProduct : Product
    {
            public CloudProduct(
                string nome,
                string descricao,
                string cpuCores,
                int ramGb,
                int networkMbps,
                int maxInstances,
                bool temGpu,
                int storageGb,
                decimal precoMensal,
                decimal precoAnual,
                string codigoDeBarras,
                Regions regiao)
                : base(nome, descricao, "Cloud")
            {
                CpuCores = cpuCores;
                RamGb = ramGb;
                NetworkMbps = networkMbps;
                MaxInstances = maxInstances;
                TemGpu = temGpu;
                StorageGb = storageGb;
                PreçoMensal = precoMensal;
                PreçoAnual = precoAnual;
                CodigoDeBarras = codigoDeBarras;
                Regiao = regiao;
            }

            public string CpuCores { get; private set; }
            public int RamGb { get; private set; }
            public int NetworkMbps { get; private set; }
            public int MaxInstances { get; private set; }
            public bool TemGpu { get; private set; }
            public int StorageGb { get; private set; }
            public decimal PreçoMensal { get; private set; }
            public decimal PreçoAnual { get; private set; }
            public string CodigoDeBarras { get; private set; }
            public Regions Regiao { get; private set; }

            public decimal PreçoMensalComDesconto { get; private set; }
            public decimal PreçoAnualComDesconto { get; private set; }

            public DateTime BackUp { get; private set; }
        }
        public enum Regions
    {
        AmericaDoNorte,
        AmericaDoSul,
        Asia,
        Europa,
        Oceania,
        Africa,
        Antártida
    }
}