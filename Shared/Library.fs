module Shared

type Server = {
    hello: unit -> Async<string>
}

