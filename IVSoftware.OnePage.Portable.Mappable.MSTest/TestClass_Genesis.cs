using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Collections;
using IVSoftware.OnePage.Portable.Mappable.MSTest.TestFixtures;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using IVSoftware.WinOS.MSTest.Extensions;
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

        [TestMethod, DoNotParallelize]        
        public void Test_GenesisBatteries()
        {
            using var te = this.TestableEpoch();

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
            Staged.IOnePageDualKeyLookup dkl;

            subtest_SetupDKL();
            subtest_UnattachedXOP_HasOPID();
            subtest_JoiningObjectsAdoptOPID();
            subtest_GenesisBatteries4();
            subtest_GenesisBatteries5();
            subtest_GenesisBatteries6();
            subtest_GenesisBatteries7();
            subtest_GenesisBatteries8();
            subtest_GenesisBatteries9();
            subtest_GenesisBatteries10();

            #region S U B T E S T S
            void subtest_SetupDKL()
            {
                dkl = new OPDualKeyLookupImpl()
                    .WithSelfBind(StdOnePageXAttributeName.opdkl);
                XElement deck = 
                    dkl
                    .XOP
                    .WithCustomAutoId<OPDualKeyLookupID>(0);

                deck.Name = nameof(StdOnePageXElementName.deck);
                Framework
                    .Model
                    .Add(deck);
                { }

                actual = Framework.Model.ToString();
                actual.ToClipboardExpected();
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
                var opm = 
                    new OPTButtonImpl()
                    .WithSelfBind();

                // First time. NOTE:
                // From Framework.GetAutoIncrementUINT()
                // "We *could* increment per-type, but deliberately choose not to."
                // ∴ We are *not* expecting OnePageMappableId.268435457.
                opid = opm.OnePageId;
                actual = opm.XOP.ToString();
                actual.ToClipboardExpected();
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
                actual.ToClipboardExpected();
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
                actual.ToClipboardExpected();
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

            async Task subtest_JoiningObjectsAdoptOPID()
            {
                Assert.IsNotNull(deck?.To<OPDualKeyLookupImpl>());
                Assert.IsTrue(dkl?.EnumKeys.Count > 0, "Expecting the first OPM has entered the DKL");

                XElement xop = dkl[(OPTButtonImplId)268435457];
                Assert.IsInstanceOfType<XElement>(
                    xop,
                    "Expecting an XOP instance that we can add more XBA to.");


                actual = xop.ToString();
                actual.ToClipboardExpected();
                { }
                expected = @" 
<xop opid=""[OPTButtonImplId.268435457]"" optb=""[OPTButtonImpl]"" />"
                ;

                var opm = new OPTEditViewImpl();

                actual = opm.XOP.ToString();
                actual.ToClipboardExpected();
                { }
                expected = @" 
<xop />"
                ;

                Assert.AreEqual(
                    expected.NormalizeResult(),
                    actual.NormalizeResult(),
                    "Expecting empty xop, because we deliberately did not call opm.WithSelfBind() to attach it."
                );

                xop
                    .SetBoundAttributeValue(
                        opm, 
                        name: opm.GetType().ToLowerCaseNameFromUpperCaseCharacters());


                actual = Framework.Model.ToString();
                actual.ToClipboardExpected();
                { } // <- FIRST TIME ONLY: Adjust the message.
                actual.ToClipboardAssert("Expecting non-auto to commandeer the XOP.");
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
            void subtest_GenesisBatteries4()
            {
            }
            void subtest_GenesisBatteries5()
            {
            }
            void subtest_GenesisBatteries6()
            {
            }
            void subtest_GenesisBatteries7()
            {
            }
            void subtest_GenesisBatteries8()
            {
            }
            void subtest_GenesisBatteries9()
            {
            }
            void subtest_GenesisBatteries10()
            {
            }
            #endregion S U B T E S T S
        }

        [TestMethod]
        public void Test_GenesisUnderDKL()
        {
            string actual, expected;
            List<string> builder = new();
            OPTButtonImpl opm;
            subtest_GenesisUnderDKL1();
            subtest_GenesisUnderDKL2();
            subtest_GenesisUnderDKL3();
            subtest_GenesisUnderDKL4();
            subtest_GenesisUnderDKL5();
            subtest_GenesisUnderDKL6();
            subtest_GenesisUnderDKL7();
            subtest_GenesisUnderDKL8();
            subtest_GenesisUnderDKL9();
            subtest_GenesisUnderDKL10();

            #region S U B T E S T S
            void subtest_GenesisUnderDKL1()
            {
            }
            void subtest_GenesisUnderDKL2()
            {
            }
            void subtest_GenesisUnderDKL3()
            {
            }
            void subtest_GenesisUnderDKL4()
            {
            }
            void subtest_GenesisUnderDKL5()
            {
            }
            void subtest_GenesisUnderDKL6()
            {
            }
            void subtest_GenesisUnderDKL7()
            {
            }
            void subtest_GenesisUnderDKL8()
            {
            }
            void subtest_GenesisUnderDKL9()
            {
            }
            void subtest_GenesisUnderDKL10()
            {
            }
            #endregion S U B T E S T S
        }


        [TestMethod]
        public void Test_GenesisUnderBrisk()
        {
            string actual, expected;
            List<string> builder = new();
            OPTButtonImpl opm;
            subtest_GenesisUnderBrisk1();
            subtest_GenesisUnderBrisk2();
            subtest_GenesisUnderBrisk3();
            subtest_GenesisUnderBrisk4();
            subtest_GenesisUnderBrisk5();
            subtest_GenesisUnderBrisk6();
            subtest_GenesisUnderBrisk7();
            subtest_GenesisUnderBrisk8();
            subtest_GenesisUnderBrisk9();
            subtest_GenesisUnderBrisk10();

            #region S U B T E S T S
            void subtest_GenesisUnderBrisk1()
            {
            }
            void subtest_GenesisUnderBrisk2()
            {
            }
            void subtest_GenesisUnderBrisk3()
            {
            }
            void subtest_GenesisUnderBrisk4()
            {
            }
            void subtest_GenesisUnderBrisk5()
            {
            }
            void subtest_GenesisUnderBrisk6()
            {
            }
            void subtest_GenesisUnderBrisk7()
            {
            }
            void subtest_GenesisUnderBrisk8()
            {
            }
            void subtest_GenesisUnderBrisk9()
            {
            }
            void subtest_GenesisUnderBrisk10()
            {
            }
            #endregion S U B T E S T S
        }
    }
}
