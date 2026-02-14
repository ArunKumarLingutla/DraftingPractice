using NXOpen;
using NXOpen.Drawings;
using System;

namespace DraftingPractice
{
    public class DraftingUtilities
    {
        public static DraftingDrawingSheet CreateDrafting(string name)
        {
            Session theSession = Session.GetSession();
            Part workPart = theSession.Parts.Work;
            Part displayPart = theSession.Parts.Display;
            string nxDirectory = Environment.GetEnvironmentVariable("UGII_BASE_DIR");
            string templatePath = System.IO.Path.Combine(nxDirectory, "DRAFTING", "templates", "Drawing-A0-Size2D-template.prt");
            UI.GetUI().NXMessageBox.Show("Template Path", NXMessageBox.DialogType.Information, templatePath);
            DraftingDrawingSheet nullDrawingSheet = null;
            DraftingDrawingSheetBuilder drawingSheetBuilder = workPart.DraftingDrawingSheets.CreateDraftingDrawingSheetBuilder(nullDrawingSheet);

            drawingSheetBuilder.Name = name;
            drawingSheetBuilder.Height = 297.0;
            drawingSheetBuilder.Length = 420.0;
            drawingSheetBuilder.ProjectionAngle = NXOpen.Drawings.DrawingSheetBuilder.SheetProjectionAngle.Third;
            drawingSheetBuilder.MetricSheetTemplateLocation = templatePath;

            //drawingSheetBuilder.DrawingSheetScale = 1.0;
            //drawingSheetBuilder.DrawingSheetUnits = DraftingDrawingSheetBuilder.DrawingSheetUnits.Millimeters;
            
            NXObject nXObject= drawingSheetBuilder.Commit();
            drawingSheetBuilder.Destroy();
            DraftingDrawingSheet draftingDrawingSheet= nXObject as DraftingDrawingSheet;
            //draftingDrawingSheet.Open();
            return draftingDrawingSheet;
        }
        public static void CreateDraftingSheet(string name)
        {
            Session theSession = Session.GetSession();
            Part workPart = theSession.Parts.Work;
            Part displayPart = theSession.Parts.Display;
            //Get the drafting sheet
            DrawingSheet draftingSheet = workPart.DraftingDrawingSheets.InsertSheet(name,DrawingSheet.StandardSheetSize.D,1,1, NXOpen.Drawings.DrawingSheet.ProjectionAngleType.FirstAngle);

        }
    }
}
