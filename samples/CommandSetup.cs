// Copyright (c) .NET Foundation and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.CommandLine;

namespace Samples;

/// <summary>
/// Demonstrates option, argument, and command construction using the
/// System.CommandLine 2.0 GA API.
/// </summary>
public static class CommandSetup
{
    public static void OptionExamples()
    {
        #region OptionWithAliases
        // Create an option with a primary name and alias.
        // In 2.0 GA the constructor accepts positional alias params.
        var nameOption = new Option<string>("--name", "-n")
        {
            Description = "The name to greet"
        };
        #endregion

        #region OptionWithDefault
        // Set a default value using the DefaultValueFactory property.
        // This replaces the beta constructor overload that accepted
        // a getDefaultValue delegate.
        var countOption = new Option<int>("--count", "-c")
        {
            Description = "Number of times to greet",
            DefaultValueFactory = _ => 1
        };
        #endregion
    }

    public static void ArgumentExample()
    {
        #region ArgumentSetup
        // Create an argument with a name and set Description via property.
        // The beta 2-parameter constructor (name, description) was removed;
        // use the single-parameter constructor + property initializer.
        var fileArgument = new Argument<string>("file")
        {
            Description = "The file to process"
        };
        #endregion
    }

    public static void AddToCommandExample()
    {
        #region AddToCommand
        var command = new Command("greet", "Greet someone");

        var nameOption = new Option<string>("--name", "-n")
        {
            Description = "The name to greet"
        };
        var fileArgument = new Argument<string>("file")
        {
            Description = "The file to process"
        };

        // Add children using the unified Add() methods.
        // These replace the beta AddOption / AddArgument / AddCommand methods.
        command.Add(nameOption);       // was: command.AddOption(nameOption)
        command.Add(fileArgument);     // was: command.AddArgument(fileArgument)

        // Collection-initializer syntax also works:
        var alt = new Command("alt", "Alternative")
        {
            nameOption,
            fileArgument
        };
        #endregion
    }
}
