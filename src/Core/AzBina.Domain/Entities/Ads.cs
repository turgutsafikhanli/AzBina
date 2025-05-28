using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzBina.Domain.Entities;

public class Ads
{
    public int Id { get; set; }
    public int Category_Id { get; set; }
    public int Room_Count { get; set; }
    public bool for_sale { get; set; }
    public decimal Price { get; set; }
    public decimal Field { get; set; }
    public decimal House_Field { get; set; }
    public int Floor { get; set; }
    public int City_Id { get; set; }
    public int District_Id { get; set; }
    public int Township_Id { get; set; }
    public string Note { get; set; }
    public int User_Id { get; set; }
    public int Types_Id { get; set; }
    public bool Deed { get; set; }
    public string Map { get; set; }
    public string Address { get; set; }
    public bool is_activated { get; set; }
    public bool is_approved { get; set; }
    public int Building_Floor { get; set; }
    public bool is_repaired { get; set; }
    public int Building_Type { get; set; }
}
