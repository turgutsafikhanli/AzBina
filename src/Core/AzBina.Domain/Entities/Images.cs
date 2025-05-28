using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzBina.Domain.Entities;

public class Images
{
    public int Id { get; set; }
    public int Ads_Id { get; set; }
    public string Image_Url { get; set; }
    public bool is_Main { get; set; }
}
