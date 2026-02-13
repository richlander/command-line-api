// Copyright (c) .NET Foundation and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.CommandLine;
using System.Threading;
using System.Threading.Tasks;

namespace Samples;

/// <summary>
/// Demonstrates setting command actions and extracting parsed values
/// using the System.CommandLine 2.0 GA API.
/// </summary>
public static class ActionHandling
{
    public static void SyncExample()
    {
        var nameOption = new Option<string>("--name", "-n")
        {
            Description = "The name to greet"
        };
        var command = new Command("greet") { nameOption };

        #region SyncAction
        // Set a synchronous action using SetAction + ParseResult.
        // This replaces the beta Handler / SetHandler pattern.
        command.SetAction(parseResult =>
        {
            string name = parseResult.GetValue(nameOption) ?? "World";
            Console.WriteLine($"Hello, {name}!");
        });
        #endregion
    }

    public static void AsyncExample()
    {
        var nameOption = new Option<string>("--name", "-n")
        {
            Description = "The name to greet"
        };
        var command = new Command("greet") { nameOption };

        #region AsyncAction
        // Set an asynchronous action.  The second parameter is a
        // CancellationToken for cooperative cancellation.
        // This replaces the beta async Handler.SetHandler pattern.
        command.SetAction(async (parseResult, ct) =>
        {
            string name = parseResult.GetValue(nameOption) ?? "World";
            await Task.Delay(100, ct);
            Console.WriteLine($"Hello, {name}!");
        });
        #endregion
    }

    public static void GetValueExample()
    {
        var nameOption = new Option<string>("--name", "-n")
        {
            Description = "The name to greet"
        };
        var command = new Command("greet") { nameOption };

        command.SetAction(parseResult =>
        {
            #region GetValue
            // Extract parsed values from ParseResult using GetValue<T>.
            // This replaces the beta model-binding approach where handler
            // parameters were automatically bound to options/arguments.
            string? name = parseResult.GetValue(nameOption);
            #endregion

            Console.WriteLine($"Hello, {name}!");
        });
    }
}
