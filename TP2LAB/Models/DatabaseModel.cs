using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TP2LAB.Models
{
    public class DatabaseModel
    {
        [DisplayName("ID базы данных")]
        public int Id { get; set; }

        [DisplayName("Название базы данных")]
        public string Name { get; set; }

        [DisplayName("Версия SQL")]
        public double Version { get; set; }

        [DisplayName("Размер (МБ)")]
        public int SizeMB { get; set; }

        [DisplayName("Описание")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [DisplayName("Поддерживает JSON")]
        public bool SupportsJson { get; set; }
    }
}