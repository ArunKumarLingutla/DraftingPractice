using NXOpen;
using NXOpen.Annotations;
using NXOpen.Drawings;
using System;

namespace DraftingPractice
{
    public class DraftingPractice
    {
        //class members
        private static NXOpen.Session theSession = null;
        private static NXOpen.UF.UFSession theUFSession = null;
        private static NXOpen.UI theUI = null;

        public static void Main(string[] args)
        {
            try
            {
                theSession = Session.GetSession();
                theUFSession = NXOpen.UF.UFSession.GetUFSession();
                theUI = NXOpen.UI.GetUI();
                NXOpen.Part workPart = theSession.Parts.Work;
                NXOpen.Part displayPart = theSession.Parts.Display;
                ProjectSetUp.InitializeTool();

                //Write your code here
                DrawingSheet drawingSheet1= DraftingUtilities.CreateDrafting("Sheet1Added");
                DrawingSheet drawingSheet2=DraftingUtilities.CreateDrafting("Sheet2Added");
                theSession.ApplicationSwitchImmediate("UG_APP_DRAFTING");

                DrawingSheet currentSheet=workPart.DrawingSheets.CurrentDrawingSheet;
                TitleBlock[] titleBlocks= workPart.DraftingManager.TitleBlocks.ToArray();

                //foreach (var titleBlock in titleBlocks) 
                //{ 
                //    if (titleBlock.) {
                //}
                EditTitleBlockBuilder editTitleBlockBuilder;
                editTitleBlockBuilder = workPart.DraftingManager.TitleBlocks.CreateEditTitleBlockBuilder(titleBlocks);
                editTitleBlockBuilder.SetCellValueForLabel("First Issued", "Hello");
                editTitleBlockBuilder.SetCellValueForLabel("Drawn By", "me");
                NXOpen.NXObject nXObject1;
                nXObject1 = editTitleBlockBuilder.Commit();

                NXOpen.NXObject[] objects1;
                objects1 = editTitleBlockBuilder.GetCommittedObjects();

                editTitleBlockBuilder.Destroy();
            }
            catch (Exception ex)
            {
                NXLogger.Instance.LogException(ex);
                NXLogger.Instance.Dispose();
                throw;
            }
        }


        public static int GetUnloadOption(string arg)
        {
            //return System.Convert.ToInt32(Session.LibraryUnloadOption.Explicitly);
            return System.Convert.ToInt32(Session.LibraryUnloadOption.Immediately);
            // return System.Convert.ToInt32(Session.LibraryUnloadOption.AtTermination);
        }

        //------------------------------------------------------------------------------
        // Following method cleanup any housekeeping chores that may be needed.
        // This method is automatically called by NX.
        //------------------------------------------------------------------------------
        public static void UnloadLibrary(string arg)
        {
            try
            {
                //---- Enter your code here -----
            }
            catch (Exception ex)
            {
                //---- Enter your exception handling code here -----
                theUI.NXMessageBox.Show("Main", NXMessageBox.DialogType.Error, ex.ToString());
            }
        }
    }
}

/*
 1. creating a point (utilities)
 2. 
 
 */
