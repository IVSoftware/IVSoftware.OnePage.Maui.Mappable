using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Collections;
using IVSoftware.OnePage.Portable.Mappable.MSTest.TestFixtures;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using IVSoftware.WinOS.MSTest.Extensions;
using System.Diagnostics;
using System.Xml.Linq;


namespace IVSoftware.OnePage.Portable.Mappable.MSTest
{
    [TestClass]
    [Agent(AgentGuidance.ExplicitlyNotApproved)]
    public sealed class TestClass_Genesis
    {
#if false && GENESIS_ABSTRACT        
        #region O N E    P A G E    D E F I N I T I O N S
        XOP means XElement for OnePage.
        OPM means OnePageMappable (some concrete implemented of IOnePageMappable).
        OPID means OnePageId, a non-nullable property of OPM.
        #endregion O N E    P A G E    D E F I N I T I O N S


        #region G E N E S I S    I N V A R I A N T S
        An XOP that holds any bound IOnePageMappable must always carry a bound Enum for its OnePageId (OPID).
        This bound OPID is allowed to be IsAuto().
        #endregion G E N E S I S    I N V A R I A N T S
        
        #region G E N E S I S   D K L
        Genesis detects when OPM objects join as XBoundAttribute, for example when:
        - An XOP joins Framework
        - An XBA joins an XOP (but only if XOP has already joined the Framework)

        Genesis arbitrates the best OPID and distributes it uniformly on the XOP.
        In the absence of [DualKeyLookupIgnore], Genesis looks for a DKL ancestor and cross-indexes the OPID<=>XOP.
        It does not replace an identical KVP.
        #endregion G E N E S I S    D K L
        
        #region G E N E S I S   B R I S K
        The ascension does not stop at the DKL, which itself has an OPID of OnePageDualKeyLookupId which typically IsAuto().
        The Framework.Model root hosts a brisk dictionary.
        The ascension ends at the root, having accumulated a complex key for Brisk. 
        E X A M P L E    o f    M U L T I P L E    D E C K
        brisk [(OnePageDualKeyLookupId)0, StdSetting.DSL]
        brisk [(OnePageDualKeyLookupId)1, StdSetting.DSL]
        #endregion G E N E S I S    B R I S K
#endif

        [AgentSkill(
            "Clipboard assistance when authoring test limits",
            "ToClipboard copies raw output; ToClipboardAssert and ToClipboardExpected prepare text for a developer to paste into test source.",
            "Clipboard helpers support authoring. Reviewed expected values and assertions define the regression test independently of the clipboard.",
            "This method guards its clipboard helper calls with Debugger.IsAttached. Preserve those guards and the handwritten test limits.",
            "Ask the user for clipboard access before running these verifications; helper calls can overwrite the user's current clipboard contents.",
            "Resolve clipboard permission explicitly rather than omitting handwritten verification, removing authoring helpers, or weakening assertions.",
            "Review generated limits before accepting them as the expected baseline; never regenerate expected values merely to make a failing test pass.")]
        [TestMethod, DoNotParallelize]        
        public async Task Test_GenesisBatteries()
        {
            using var te = this.OnePageTestableEpoch();

            using var local = this.WithOnDispose(
                onInit: (sender, e) =>
                {
                    Framework.Model.RemoveAll();
                },
                onDispose: (sender, e) =>
                {
                    Framework.Model.RemoveAll();
                });

            string actual, expected;
            List<string> builder = new();
            Enum? opid;
            XElement? deck;
            IOnePageDualKeyLookup dkl = new OPDualKeyLookupImpl();
            await dkl.Ready;

            subtest_SetupDKL();
            subtest_UnattachedXOP_HasOPID();
            subtest_JoiningObjectsAdoptOPID();
            subtest_PreboundXOPJoinsFramework_ArbitratesAndDistributesOPID();
            await subtest_XBAJoinsAttachedXOP_ArbitratesAndDistributesOPID();
            await subtest_XBAJoinsDetachedXOP_DefersIndexingUntilFrameworkJoin();
            await subtest_PlainDKLUpgradesToOnePageDKLOnObjectBound();
            await subtest_DKL_CrossIndexesWinningOPID();
            subtest_DKL_IdenticalMappingIsNotReplaced();
            subtest_DualKeyLookupIgnore_PreservesOPIDWithoutDKLMapping();
            subtest_Brisk_AscendsPastDKLAndDistinguishesDecks();

            #region S U B T E S T S
            void subtest_SetupDKL()
            {
                var xba = dkl.XOP.Attribute(nameof(StdOnePageXAttributeName.opdkl)) as XBoundAttribute;
                Assert.IsNotNull(xba);
                Assert.AreSame(dkl, xba.Tag);
                XElement deck =
                    dkl
                    .XOP
                    .WithCustomAutoId<OPDualKeyLookupID>(0);

                deck.Name = nameof(StdOnePageXElementName.deck);
                Framework
                    .Model
                    .Add(deck);
                Assert.AreSame(xba, deck.Attribute(nameof(StdOnePageXAttributeName.opdkl)));
                Assert.AreSame(dkl, xba.Tag);
                Assert.AreSame(dkl, deck.To<OPDualKeyLookupImpl>());

                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"" />
</model>"
                ;
                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting DKL with OPID."
                );
            }

            void subtest_UnattachedXOP_HasOPID()
            {
                var opm = new OPTButtonImpl();

                // First time. NOTE:
                // From Framework.GetAutoIncrementUINT()
                // "We *could* increment per-type, but deliberately choose not to."
                // ∴ We are *not* expecting OnePageMappableId.268435457.
                opid = opm.OnePageId;
                actual = opm.XOP.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<xop opid=""[OPTButtonImplId.268435457]"" optb=""[OPTButtonImpl]"" />"
                ;

                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting auto."
                );

                // Second time
                opid = opm.OnePageId;
                actual = opm.XOP.ToString();

                // Reuse expected
                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting auto."
                );


                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"" />
</model>"
                ;

                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting DKL only."
                );

                deck = Framework.Model.Element(nameof(StdOnePageXElementName.deck));


                using (this.WithOnDispose(
                    onInit: (sender, e) =>
                    {
                        dkl.BeforeModifyMapping += localBeforeModifyMapping;
                    },
                    onDispose: (sender, e) =>
                    {
                        dkl.BeforeModifyMapping -= localBeforeModifyMapping;
                    }))
                {
                    deck?.Add(opm.XOP);
                }

                void localBeforeModifyMapping(object? sender, BeforeModifyMappingCancelEventArgs e)
                {
                    throw new NotImplementedException();
                }

                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"">
    <xop opid=""[OPTButtonImplId.268435457]"" optb=""[OPTButtonImpl]"" />
  </deck>
</model>"
                ;

                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting result to match."
                );
            }

            void subtest_JoiningObjectsAdoptOPID()
            {
                Assert.AreSame(dkl, deck?.To<OPDualKeyLookupImpl>());
                Assert.IsTrue(dkl?.EnumKeys.Count == 1, "Expecting the first OPM has entered the DKL");

                XElement xop = dkl[(OPTButtonImplId)268435457];
                Assert.IsInstanceOfType<XElement>(
                    xop,
                    "Expecting an XOP instance that we can add more XBA to.");


                actual = xop.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<xop opid=""[OPTButtonImplId.268435457]"" optb=""[OPTButtonImpl]"" />"
                ;

                var opm = new OPTEditViewImpl();

                actual = opm.XOP.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<xop opid=""[AddEditDeleteMore.Edit]"" optev=""[OPTEditViewImpl]"" />"
                ;

                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting the edit view to self-bind before it joins the button."
                );

                xop
                    .SetBoundAttributeValue(
                        opm, 
                        name: opm.GetType().ToLowerCaseNameFromUpperCaseCharacters());


                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { } // <- FIRST TIME ONLY: Adjust the message.
                if (Debugger.IsAttached) actual.ToClipboardAssert("Expecting non-auto to commandeer the XOP.");
                { }
                expected = @" 
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"">
    <xop opid=""[AddEditDeleteMore.Edit]"" optb=""[OPTButtonImpl]"" optev=""[OPTEditViewImpl]"" />
  </deck>
</model>";

                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting non-auto to commandeer the XOP."
                );
            }
            void subtest_PreboundXOPJoinsFramework_ArbitratesAndDistributesOPID()
            {
                var optb = new OPTButtonImpl();
                var optev = new OPTViewImpl { OnePageId = OPTViewImplId.Scan };

                // Assemble on a plain, detached XOP.
                // Joining Framework will exercise Genesis arbitration.
                XElement xop =
                    new XElement(nameof(StdOnePageXElementName.xop))
                    .WithBoundOPID(optb.OnePageId);

                xop.SetBoundAttributeValue(optb, name: "optb");

                // Gabriel, you unnecessarily hand-wrote these strings;
                Assert.AreEqual("optb", optb.GetType().ToLowerCaseNameFromUpperCaseCharacters());

                xop.SetBoundAttributeValue(optev, name: "optev");

                actual = xop.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<xop opid=""[OPTButtonImplId.268435458]"" optb=""[OPTButtonImpl]"" optev=""[OPTViewImpl]"" />"
                ;

                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting both objects prebound while the detached XOP still carries its auto OPID."
                );

                Assert.IsNotNull(deck, "Expecting the established deck.");
                deck.Add(xop);
                Assert.IsTrue(dkl?.EnumKeys.Count == 2, "Expecting the first OPM has entered the DKL");

                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                { }
                expected = @" 
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"">
    <xop opid=""[AddEditDeleteMore.Edit]"" optb=""[OPTButtonImpl]"" optev=""[OPTEditViewImpl]"" />
    <xop opid=""[OPTViewImplId.Scan]"" optb=""[OPTButtonImpl]"" optev=""[OPTViewImpl]"" />
  </deck>
</model>"
                ;

                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting the prebound XOP to adopt the declared OPID when it joins Framework."
                );
            }
            async Task subtest_XBAJoinsAttachedXOP_ArbitratesAndDistributesOPID()
            {
                Framework.Model.RemoveAll();
                te.ResetEpoch();

                dkl = new OPDualKeyLookupImpl();
                await dkl.Ready;
                subtest_SetupDKL();
                deck = dkl.XOP;

                var optb = new OPTButtonImpl();
                var xop = optb.XOP;
                deck.Add(xop);

                Assert.AreSame(deck, xop.Parent);
                Assert.IsTrue(optb.OnePageId.IsAuto());
                Assert.AreEqual(optb.OnePageId, xop.ToOPID(out var opidBinding));
                Assert.IsNotNull(opidBinding);

                var optv = new OPTViewImpl { OnePageId = OPTViewImplId.Settings };
                var name = optv.GetType().ToLowerCaseNameFromUpperCaseCharacters();
                xop.SetBoundAttributeValue(optv, name: name);

                actual = Framework.Model.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                expected = @"
<model>
  <deck opid=""[OPDualKeyLookupID.0]"" opdkl=""[OPDualKeyLookupImpl]"">
    <xop opid=""[OPTViewImplId.Settings]"" optb=""[OPTButtonImpl]"" optv=""[OPTViewImpl]"" />
  </deck>
</model>";

                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting the incoming declaration to win on the attached XOP."
                );

                Assert.AreSame(optv, (xop.Attribute(name) as XBoundAttribute)?.Tag);
                Assert.AreEqual((Enum)OPTViewImplId.Settings, xop.ToOPID(out var winningBinding));
                Assert.AreSame(opidBinding, winningBinding);
                Assert.AreEqual((Enum)OPTViewImplId.Settings, optv.OnePageId);
                Assert.AreEqual((Enum)OPTViewImplId.Settings, optb.OnePageId,
                    "Expecting Genesis to distribute the winning OPID to the original button.");
            }
            async Task subtest_XBAJoinsDetachedXOP_DefersIndexingUntilFrameworkJoin()
            {
                Framework.Model.RemoveAll();
                te.ResetEpoch();

                dkl = new OPDualKeyLookupImpl();
                await dkl.Ready;
                subtest_SetupDKL();
                deck = dkl.XOP;

                // The button owns this self-bound XOP before it joins the deck.
                var optb = new OPTButtonImpl();
                var xop = optb.XOP;
                var originalOPID = optb.OnePageId;

                Assert.IsTrue(originalOPID.IsAuto());
                Assert.AreEqual(originalOPID, xop.ToOPID());
                Assert.IsNull(xop.Parent);
                Assert.AreEqual(0, dkl.EnumKeys.Count);

                var optv = new OPTViewImpl { OnePageId = OPTViewImplId.Settings };
                xop.SetBoundAttributeValue(
                    optv,
                    name: optv.GetType().ToLowerCaseNameFromUpperCaseCharacters());

                actual = xop.ToString();
                if (Debugger.IsAttached) actual.ToClipboardExpected();
                expected = @"
<xop opid=""[OPTViewImplId.Settings]"" optb=""[OPTButtonImpl]"" optv=""[OPTViewImpl]"" />";

                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting Genesis arbitration on the detached XOP."
                );

                Assert.AreEqual((Enum)OPTViewImplId.Settings, xop.ToOPID());
                Assert.AreEqual((Enum)OPTViewImplId.Settings, optb.OnePageId);
                Assert.AreEqual((Enum)OPTViewImplId.Settings, optv.OnePageId);
                Assert.IsNull(xop.Parent);
                Assert.AreEqual(0, dkl.EnumKeys.Count,
                    "Expecting indexing to wait for Framework admission.");

                deck.Add(xop);

                Assert.AreSame(deck, xop.Parent);
                Assert.AreEqual(1, dkl.EnumKeys.Count);
                Assert.AreSame(xop, dkl[OPTViewImplId.Settings]);
                Assert.IsFalse(dkl.TryGetValue(originalOPID, out _));
            }
            async Task subtest_PlainDKLUpgradesToOnePageDKLOnObjectBound()
            {
                Framework.Model.RemoveAll();
                te.ResetEpoch();

                var scan = new XElement(nameof(StdOnePageXElementName.xop));
                var settings = new XElement(nameof(StdOnePageXElementName.xop));
                IDualKeyLookup plain = new DualKeyLookup
                {
                    [OPTViewImplId.Scan] = scan,
                    [OPTViewImplId.Settings] = settings
                };

                // Inspect the live Tag before either host joins Framework.Model.
                const string name = nameof(StdOnePageXAttributeName.opdkl);
                var first = new XElement(nameof(StdOnePageXElementName.deck));
                first.SetBoundAttributeValue(plain, name: name);
                var binding = first.Attribute(name) as XBoundAttribute;
                Assert.IsNotNull(binding);
                Assert.AreNotSame(plain, binding.Tag);
                Assert.IsInstanceOfType<IOnePageDualKeyLookup>(binding.Tag);
                var upgraded = (IOnePageDualKeyLookup)binding.Tag;
                await upgraded.Ready;

                Assert.AreEqual(2, upgraded.EnumKeys.Count);
                Assert.AreSame(scan, upgraded[OPTViewImplId.Scan]);
                Assert.AreSame(settings, upgraded[OPTViewImplId.Settings]);
                Assert.AreEqual((Enum)OPTViewImplId.Scan, upgraded[scan]);
                Assert.AreEqual((Enum)OPTViewImplId.Settings, upgraded[settings]);

                // A fresh binding exercises ObjectBound again with a OnePage lookup.
                var second = new XElement(nameof(StdOnePageXElementName.deck));
                second.SetBoundAttributeValue(upgraded, name: name);
                var retained = second.Attribute(name) as XBoundAttribute;
                Assert.IsNotNull(retained);
                Assert.AreSame(upgraded, retained.Tag,
                    "Expecting an existing OnePage lookup to be retained by reference.");
                Assert.AreSame(upgraded, binding.Tag);
            }

            async Task subtest_DKL_CrossIndexesWinningOPID()
            {
                Framework.Model.RemoveAll();
                te.ResetEpoch();

                dkl = new OPDualKeyLookupImpl();
                await dkl.Ready;
                subtest_SetupDKL();
                deck = dkl.XOP;

                var optb = new OPTButtonImpl();
                var xop = optb.XOP;
                var originalOPID = optb.OnePageId;
                Assert.IsTrue(originalOPID.IsAuto());
                deck.Add(xop);

                Assert.AreSame(xop, dkl[originalOPID]);
                Assert.AreEqual(originalOPID, dkl[xop]);
                Assert.AreEqual(1, dkl.Count);
                Assert.AreEqual(1, dkl.EnumKeys.Count);

                var optv = new OPTViewImpl { OnePageId = OPTViewImplId.Settings };
                xop.SetBoundAttributeValue(
                    optv,
                    name: optv.GetType().ToLowerCaseNameFromUpperCaseCharacters());

                Assert.AreSame(xop, dkl[OPTViewImplId.Settings]);
                Assert.AreEqual((Enum)OPTViewImplId.Settings, dkl[xop]);
                Assert.IsFalse(dkl.TryGetValue(originalOPID, out _),
                    "Expecting the superseded automatic OPID to be retired.");
                Assert.AreEqual(1, dkl.Count);
                Assert.AreEqual(1, dkl.EnumKeys.Count);
            }
            void subtest_DKL_IdenticalMappingIsNotReplaced()
            {
            }
            void subtest_DualKeyLookupIgnore_PreservesOPIDWithoutDKLMapping()
            {
            }
            void subtest_Brisk_AscendsPastDKLAndDistinguishesDecks()
            {
            }
            #endregion S U B T E S T S
        }
    }
}
