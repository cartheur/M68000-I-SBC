// Adapted from the baseline Srai handler. Copyright 2008-2025 Cartheur Research B.V.
// See ../baseline/LICENSE and ../baseline/UPSTREAM.md.
using System;
using System.Xml;
using Cartheur.Animals.Core;
using Cartheur.Animals.Utilities;

namespace Cartheur.Animals.AeonTagHandlers;

public class Srai : AeonTagHandler
{
    // The engine invokes Chat synchronously, including nested redirects.
    [ThreadStatic] private static int depth;

    public Srai(Aeon aeon, User user, SubQuery query, Request request, Result result, XmlNode node)
        : base(aeon, user, query, request, result, node) { }

    protected override string ProcessChange()
    {
        if (Environment.GetEnvironmentVariable("AEON_TRACE") == "1")
            Console.Error.WriteLine($"[{depth}] {Query.Trajectory} | {Query.Template} -> {TemplateNode.InnerText}");
        if (TemplateNode.InnerText.Length == 0)
            return string.Empty;
        if (depth >= 16)
            return "Could you rephrase that?";
        depth++;
        try
        {
            var next = new Request(TemplateNode.InnerText, ThisUser, ThisAeon)
            {
                StartedOn = UserRequest.StartedOn
            };
            var result = ThisAeon.Chat(next);
            UserRequest.HasTimedOut = next.HasTimedOut;
            return result.Output;
        }
        finally
        {
            depth--;
        }
    }
}
