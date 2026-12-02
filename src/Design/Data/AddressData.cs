using System.Collections.Immutable;

namespace Werecodent.CreateAndFake.Design.Data;

/// <summary>Provides pools of address data.</summary>
internal static class AddressData
{
    /// <summary>Possible state data for randomization.</summary>
    public static ImmutableArray<StateDetails> States { get; } =
    [
        new()
        {
            Name = "Alabama",
            Abbreviation = "AL",
            Capitol = "Montgomery",
        },
        new()
        {
            Name = "Alaska",
            Abbreviation = "AK",
            Capitol = "Juneau",
        },
        new()
        {
            Name = "Arizona",
            Abbreviation = "AZ",
            Capitol = "Phoenix",
        },
        new()
        {
            Name = "Arkansas",
            Abbreviation = "AR",
            Capitol = "Little Rock",
        },
        new()
        {
            Name = "California",
            Abbreviation = "CA",
            Capitol = "Sacramento",
        },
        new()
        {
            Name = "Colorado",
            Abbreviation = "CO",
            Capitol = "Denver",
        },
        new()
        {
            Name = "Connecticut",
            Abbreviation = "CT",
            Capitol = "Hartford",
        },
        new()
        {
            Name = "Delaware",
            Abbreviation = "DE",
            Capitol = "Dover",
        },
        new()
        {
            Name = "Florida",
            Abbreviation = "FL",
            Capitol = "Tallahassee",
        },
        new()
        {
            Name = "Georgia",
            Abbreviation = "GA",
            Capitol = "Atlanta",
        },
        new()
        {
            Name = "Hawaii",
            Abbreviation = "HI",
            Capitol = "Honolulu",
        },
        new()
        {
            Name = "Idaho",
            Abbreviation = "ID",
            Capitol = "Boise",
        },
        new()
        {
            Name = "Illinois",
            Abbreviation = "IL",
            Capitol = "Springfield",
        },
        new()
        {
            Name = "Indiana",
            Abbreviation = "IN",
            Capitol = "Indianapolis",
        },
        new()
        {
            Name = "Iowa",
            Abbreviation = "IA",
            Capitol = "Des Moines",
        },
        new()
        {
            Name = "Kansas",
            Abbreviation = "KS",
            Capitol = "Topeka",
        },
        new()
        {
            Name = "Kentucky",
            Abbreviation = "KY",
            Capitol = "Frankfort",
        },
        new()
        {
            Name = "Louisiana",
            Abbreviation = "LA",
            Capitol = "Baton Rouge",
        },
        new()
        {
            Name = "Maine",
            Abbreviation = "ME",
            Capitol = "Augusta",
        },
        new()
        {
            Name = "Maryland",
            Abbreviation = "MD",
            Capitol = "Annapolis",
        },
        new()
        {
            Name = "Massachusetts",
            Abbreviation = "MA",
            Capitol = "Boston",
        },
        new()
        {
            Name = "Michigan",
            Abbreviation = "MI",
            Capitol = "Lansing",
        },
        new()
        {
            Name = "Minnesota",
            Abbreviation = "MN",
            Capitol = "Saint Paul",
        },
        new()
        {
            Name = "Mississippi",
            Abbreviation = "MS",
            Capitol = "Jackson",
        },
        new()
        {
            Name = "Missouri",
            Abbreviation = "MO",
            Capitol = "Jefferson City",
        },
        new()
        {
            Name = "Montana",
            Abbreviation = "MT",
            Capitol = "Helena",
        },
        new()
        {
            Name = "Nebraska",
            Abbreviation = "NE",
            Capitol = "Lincoln",
        },
        new()
        {
            Name = "Nevada",
            Abbreviation = "NV",
            Capitol = "Carson City",
        },
        new()
        {
            Name = "New Hampshire",
            Abbreviation = "NH",
            Capitol = "Concord",
        },
        new()
        {
            Name = "New Jersey",
            Abbreviation = "NJ",
            Capitol = "Trenton",
        },
        new()
        {
            Name = "New Mexico",
            Abbreviation = "NM",
            Capitol = "Santa Fe",
        },
        new()
        {
            Name = "New York",
            Abbreviation = "NY",
            Capitol = "Albany",
        },
        new()
        {
            Name = "North Carolina",
            Abbreviation = "NC",
            Capitol = "Raleigh",
        },
        new()
        {
            Name = "North Dakota",
            Abbreviation = "ND",
            Capitol = "Bismarck",
        },
        new()
        {
            Name = "Ohio",
            Abbreviation = "OH",
            Capitol = "Columbus",
        },
        new()
        {
            Name = "Oklahoma",
            Abbreviation = "OK",
            Capitol = "Oklahoma City",
        },
        new()
        {
            Name = "Oregon",
            Abbreviation = "OR",
            Capitol = "Salem",
        },
        new()
        {
            Name = "Pennsylvania",
            Abbreviation = "PA",
            Capitol = "Harrisburg",
        },
        new()
        {
            Name = "Rhode Island",
            Abbreviation = "RI",
            Capitol = "Providence",
        },
        new()
        {
            Name = "South Carolina",
            Abbreviation = "SC",
            Capitol = "Columbia",
        },
        new()
        {
            Name = "South Dakota",
            Abbreviation = "SD",
            Capitol = "Pierre",
        },
        new()
        {
            Name = "Tennessee",
            Abbreviation = "TN",
            Capitol = "Nashville",
        },
        new()
        {
            Name = "Texas",
            Abbreviation = "TX",
            Capitol = "Austin",
        },
        new()
        {
            Name = "Utah",
            Abbreviation = "UT",
            Capitol = "Salt Lake City",
        },
        new()
        {
            Name = "Vermont",
            Abbreviation = "VT",
            Capitol = "Montpelier",
        },
        new()
        {
            Name = "Virginia",
            Abbreviation = "VA",
            Capitol = "Richmond",
        },
        new()
        {
            Name = "Washington",
            Abbreviation = "WA",
            Capitol = "Olympia",
        },
        new()
        {
            Name = "West Virginia",
            Abbreviation = "WV",
            Capitol = "Charleston",
        },
        new()
        {
            Name = "Wisconsin",
            Abbreviation = "WI",
            Capitol = "Madison",
        },
        new()
        {
            Name = "Wyoming",
            Abbreviation = "WY",
            Capitol = "Cheyenne",
        },
    ];
}
