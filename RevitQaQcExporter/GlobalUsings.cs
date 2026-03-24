// Global using aliases to resolve ambiguities when building for Revit 2025+
// (net8.0-windows with UseWindowsForms injects implicit 'using System.Windows.Forms;'
//  which conflicts with Autodesk.Revit.DB / Autodesk.Revit.UI types of the same name)
#if REVIT2025_OR_GREATER
global using View = Autodesk.Revit.DB.View;
global using TaskDialog = Autodesk.Revit.UI.TaskDialog;
#endif
