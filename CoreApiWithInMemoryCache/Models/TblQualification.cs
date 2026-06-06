using System;
using System.Collections.Generic;

namespace CoreApiWithInMemoryCache.Models;

public partial class TblQualification
{
    public int QualificationId { get; set; }

    public string? QualificationName { get; set; }

    public virtual ICollection<TblEnquiry> TblEnquiries { get; set; }  
}
