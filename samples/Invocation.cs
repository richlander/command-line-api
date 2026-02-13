// Copyright (c) .NET Foundation and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.CommandLine;
using System.Threading.Tasks;

namespace Samples;

/// <summary>
/// Demonstrates parsing and invoking commands using the
/// System.CommandLine 2.0 GA API.
/// </summary>
public static class Invocation
{
    public static void SyncInvokeExample(string[] args)
    {
        var command = new RootCommand("Sample app");
        command.SetAction(parseResult =>
        {
            Console.WriteLine("Running...");
        });

        #region ParseAndInvoke
        // Parse then invoke synchronously.
        // In 2.0 GA, Invoke() is called on the ParseResult returned
        // by Command.Parse().  This replaces the beta pattern of
        // calling RootCommand.InvokeAsync(args) directly.
        int exitCode = command.Parse(args).Invoke();
        #endregion
    }

    public static async Task AsyncInvokeExample(string[] args)
    {
        var command = new RootCommand("Sample app");
        command.SetAction(async (parseResult, ct) =>
        {
            await Task.Delay(100, ct);
            Console.WriteLine("Running async...");
        });

        #region ParseAndInvokeAsync
        // Parse then invoke asynchronously.
        // This replaces the beta pattern of calling
        // RootCommand.InvokeAsync(args) directly.
        int exitCode = await command.Parse(args).InvokeAsync();
        #endregion
    }
}
