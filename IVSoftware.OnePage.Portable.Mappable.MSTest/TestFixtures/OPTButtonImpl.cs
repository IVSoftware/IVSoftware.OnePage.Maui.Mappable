using IVSoftware.OnePage.Portable.Interface.Clickables;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.MSTest.TestFixtures
{
    enum OPTButtonImplId { Create }
    class OPTButtonImpl : OPMappableImpl
    {
        public override Enum DefaultOnePageId => OPTButtonImplId.Create.Auto();
    }

    class OPTEditViewImpl : OPMappableImpl
    {
        public override Enum DefaultOnePageId => AddEditDeleteMore.Edit;
    }
}
