export interface Comment { 
    id: number 
    content : string 
    note : number 
    commentDate : Date
    approve : boolean
    userId : number;
    eventId : number;
}

export interface CommentResponseDto { 
    id: number 
    content : string 
    note : number 
    commentDate : Date
    approve? : boolean
    userId : number;
    eventId : number;
}

export interface UpdateComment{
    content? : string;
    note? : number;
    approve? : boolean;
}