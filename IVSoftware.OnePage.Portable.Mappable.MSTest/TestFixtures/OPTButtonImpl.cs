using IVSoftware.OnePage.Portable.Interface.Clickables;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.MSTest.TestFixtures
{
    enum OPTButtonImplId
    {
        Create,

        Scan,

        Settings,
    }
    class OPTButtonImpl : OPMappableImpl
    {
        /// <summary>
        /// Provides a stable default identity allocated once per instance.
        /// </summary>
        /// <remarks>
        /// The property initializer calls Auto() once during construction.
        /// An expression-bodied getter would allocate on every read, changing
        /// OnePageId while its backing field remains null.
        /// </remarks>
        public override Enum DefaultOnePageId { get; } = OPTButtonImplId.Create.Auto();
    }
    enum OPTViewImplId 
    { 
        Create,

        Scan,

        Settings,
    }
    class OPTViewImpl : OPMappableImpl
    {
        /// <summary>
        /// Provides a stable default identity allocated once per instance.
        /// </summary>
        /// <remarks>
        /// The property initializer calls Auto() once during construction.
        /// An expression-bodied getter would allocate on every read, changing
        /// OnePageId while its backing field remains null.
        /// </remarks>
        public override Enum DefaultOnePageId { get; } = OPTViewImplId.Create.Auto();
    }

    class OPTEditViewImpl : OPMappableImpl
    {
        public override Enum DefaultOnePageId => AddEditDeleteMore.Edit;
    }
}
